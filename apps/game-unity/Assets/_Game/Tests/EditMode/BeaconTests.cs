using NUnit.Framework;

namespace Observatory.Greybox.Tests
{
    /// <summary>The beacon payload is valid JSON with the agreed keys, whatever the version string holds.</summary>
    public class BeaconTests
    {
        [Test]
        public void PayloadHasTheAgreedKeys()
        {
            Assert.That(Beacon.ToJson("smoke_success", "1.0", 7, 12044),
                Is.EqualTo("{\"event\":\"smoke_success\",\"version\":\"1.0\",\"step\":7,\"elapsed_ms\":12044}"));
        }

        [Test]
        public void QuotesAndBackslashesAreEscaped()
        {
            var json = Beacon.ToJson("smoke_failure", "1.0\",\"x\":\"\\", 3, 1);
            Assert.That(json, Does.Contain("\"version\":\"1.0\\\",\\\"x\\\":\\\"\\\\\""));
            Assert.That(json, Does.Not.Contain("\"x\":"), "no injected key");
        }
    }
}
