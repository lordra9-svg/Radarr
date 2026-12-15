using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using NzbDrone.Core.MetadataSource.SkyHook;
using NzbDrone.Core.MetadataSource.SkyHook.Resource;

namespace NzbDrone.Core.Test.MetadataSource.SkyHook
{
    [TestFixture]
    public class SkyHookProxyOrderingFixture
    {
        [Test]
        public void exact_title_and_year_match_moves_first_and_preserves_other_order()
        {
            var older = new MovieResource { Title = "Halloween", Year = 1978, TmdbId = 1 };
            var unrelated = new MovieResource { Title = "Unrelated", Year = 2018, TmdbId = 2 };
            var exact = new MovieResource { Title = "Halloween", Year = 2018, TmdbId = 3 };

            var ordered = SkyHookProxy.OrderExactMatchFirst(
                new List<MovieResource> { older, unrelated, exact },
                "halloween",
                2018);

            ordered.Should().ContainInOrder(exact, older, unrelated);
        }
    }
}
