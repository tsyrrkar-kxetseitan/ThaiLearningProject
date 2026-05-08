using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ThaiLearning.Client
{
    public static class SoapClient
    {
        // Accept self-signed certificates from IIS Express during development
        private static readonly HttpClient httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (msg, cert, chain, errors) => true
        });

        public static async Task<XDocument> CallAsync(string url, string soapAction, XElement body)
        {
            var envelope = new XDocument(
                new XElement(XName.Get("Envelope", "http://schemas.xmlsoap.org/soap/envelope/"),
                    new XAttribute(XNamespace.Xmlns + "soap", "http://schemas.xmlsoap.org/soap/envelope/"),
                    new XElement(XName.Get("Body", "http://schemas.xmlsoap.org/soap/envelope/"),
                        body
                    )
                )
            );

            var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Add("SOAPAction", soapAction);
            request.Content = new StringContent(envelope.ToString(), Encoding.UTF8, "text/xml");

            var response = await httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var responseBody = await response.Content.ReadAsStringAsync();
            return XDocument.Parse(responseBody);
        }
    }
}