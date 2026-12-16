using System;
using Dapper;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.Authentication;
using NzbDrone.Core.Test.Framework;

namespace NzbDrone.Core.Test.Authentication
{
    [TestFixture]
    public class UserRepositoryFixture : DbTest<UserRepository, User>
    {
        [Test]
        public void update_if_unchanged_should_upgrade_legacy_user_with_null_iterations()
        {
            var user = Subject.Insert(new User
            {
                Identifier = Guid.NewGuid(),
                Username = "legacy",
                Password = "old-hash",
                Salt = "old-salt",
                Iterations = 10000
            });

            using (var connection = Db.OpenConnection())
            {
                connection.Execute(@"UPDATE ""Users"" SET ""Salt"" = NULL, ""Iterations"" = NULL WHERE ""Id"" = @Id", new { user.Id });
            }

            var loaded = Subject.FindUser("legacy");
            loaded.Salt.Should().BeNull();
            loaded.Iterations.Should().Be(0);

            loaded.Password = "new-hash";
            loaded.Salt = "new-salt";
            loaded.Iterations = 220000;

            Subject.UpdateIfUnchanged(loaded, "old-hash", null, 0).Should().BeTrue();

            var reloaded = Subject.FindUser("legacy");
            reloaded.Password.Should().Be("new-hash");
            reloaded.Salt.Should().Be("new-salt");
            reloaded.Iterations.Should().Be(220000);
        }

        [Test]
        public void update_if_unchanged_should_reject_a_changed_credential_tuple()
        {
            var user = Subject.Insert(new User
            {
                Identifier = Guid.NewGuid(),
                Username = "admin",
                Password = "old-hash",
                Salt = "old-salt",
                Iterations = 10000
            });

            user.Password = "stale-rehash";
            user.Salt = "stale-salt";
            user.Iterations = 220000;

            Subject.UpdateIfUnchanged(user, "wrong-hash", "old-salt", 10000).Should().BeFalse();

            var reloaded = Subject.FindUser("admin");
            reloaded.Password.Should().Be("old-hash");
            reloaded.Salt.Should().Be("old-salt");
            reloaded.Iterations.Should().Be(10000);
        }

        [Test]
        public void update_username_should_preserve_concurrently_changed_credentials()
        {
            var user = Subject.Insert(new User
            {
                Identifier = Guid.NewGuid(),
                Username = "admin",
                Password = "old-hash",
                Salt = "old-salt",
                Iterations = 10000
            });

            using (var connection = Db.OpenConnection())
            {
                connection.Execute(
                    @"UPDATE ""Users"" SET ""Password"" = @Password, ""Salt"" = @Salt, ""Iterations"" = @Iterations WHERE ""Id"" = @Id",
                    new { Password = "new-hash", Salt = "new-salt", Iterations = 220000, user.Id });
            }

            Subject.UpdateUsername(user.Id, "renamed").Should().BeTrue();

            var reloaded = Subject.FindUser("renamed");
            reloaded.Password.Should().Be("new-hash");
            reloaded.Salt.Should().Be("new-salt");
            reloaded.Iterations.Should().Be(220000);
        }
    }
}
