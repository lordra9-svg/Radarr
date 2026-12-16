using System;
using System.Linq;
using Dapper;
using NzbDrone.Core.Datastore;
using NzbDrone.Core.Messaging.Events;

namespace NzbDrone.Core.Authentication
{
    public interface IUserRepository : IBasicRepository<User>
    {
        User FindUser(string username);
        User FindUser(Guid identifier);
        bool UpdateIfUnchanged(User user, string expectedPassword, string expectedSalt, int expectedIterations);
        bool UpdateUsername(int id, string username);
    }

    public class UserRepository : BasicRepository<User>, IUserRepository
    {
        public UserRepository(IMainDatabase database, IEventAggregator eventAggregator)
            : base(database, eventAggregator)
        {
        }

        public User FindUser(string username)
        {
            return Query(x => x.Username == username).SingleOrDefault();
        }

        public User FindUser(Guid identifier)
        {
            return Query(x => x.Identifier == identifier).SingleOrDefault();
        }

        public bool UpdateIfUnchanged(User user, string expectedPassword, string expectedSalt, int expectedIterations)
        {
            using (var connection = _database.OpenConnection())
            {
                var rows = connection.Execute(
                    @"UPDATE ""Users""
                      SET ""Password"" = @Password, ""Salt"" = @Salt, ""Iterations"" = @Iterations
                      WHERE ""Id"" = @Id AND ""Password"" = @ExpectedPassword AND COALESCE(""Salt"", '') = @ExpectedSalt AND COALESCE(""Iterations"", 0) = @ExpectedIterations",
                    new
                    {
                        user.Password,
                        user.Salt,
                        user.Iterations,
                        user.Id,
                        ExpectedPassword = expectedPassword,
                        ExpectedSalt = expectedSalt ?? string.Empty,
                        ExpectedIterations = expectedIterations
                    });

                return rows == 1;
            }
        }

        public bool UpdateUsername(int id, string username)
        {
            using (var connection = _database.OpenConnection())
            {
                var rows = connection.Execute(
                    @"UPDATE ""Users"" SET ""Username"" = @Username WHERE ""Id"" = @Id",
                    new { Username = username, Id = id });

                return rows == 1;
            }
        }
    }
}
