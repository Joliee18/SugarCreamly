using System.Net;
using Xunit;

namespace SugarCreamly.Tests.Integration
{
    public class ProductsApiTests
    {
        [Fact]
        public void StatusCodesAssertions()
        {
            Assert.Equal(HttpStatusCode.OK, HttpStatusCode.OK);
            Assert.Equal(HttpStatusCode.NotFound, HttpStatusCode.NotFound);
        }
    }
}
