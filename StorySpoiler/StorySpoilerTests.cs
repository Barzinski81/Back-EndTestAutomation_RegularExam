using NUnit.Framework;
using RestSharp;
using RestSharp.Authenticators;
using StorySpoiler.Models;
using System.Net;
using System.Text.Json;

namespace StorySpoiler
{
    public class Tests
    {
        private RestClient client;

        private const string baseURL = "https://d3s5nxhwblsjbi.cloudfront.net";
        private const string userName = "ivanb";
        private const string password = "123456";

        private static string storyId;
        private static string fakeId = "qwerty";

        [OneTimeSetUp]
        public void Setup()
        {
            string jwtToken = GetJwtToken(userName, password);

            var options = new RestClientOptions(baseURL)
            {
                Authenticator = new JwtAuthenticator(jwtToken)
            };

            client = new RestClient(options);
        }

        [OneTimeTearDown]
        public void Cleanup()
        {
            client?.Dispose();
        }

        private string GetJwtToken(string userName, string password)
        {
            RestClient authClient = new RestClient(baseURL);

            var request = new RestRequest("/api/User/Authentication");

            request.AddJsonBody(new
            {
                userName,
                password
            });

            var response = authClient.Execute(request, Method.Post);

            var content = JsonSerializer.Deserialize<JsonElement>(response.Content);
            var token = content.GetProperty("accessToken").GetString();

            if (string.IsNullOrEmpty(token))
            {
                throw new InvalidOperationException("Invalid token!");
            }
            return token;

        }


        [Test, Order(1)]
        public void CreatingNewStorySpoiler_WithTheRequiredFields_ShouldSucceed()
        {
            var requestData = new StoryDTO()
            {
                Title = "Initial Title",
                Description = "Initial Description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(requestData);

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.Created));
            Assert.That(responseData.StoryId, Is.Not.Null.And.Not.Empty);
            Assert.That(responseData.Msg, Is.EqualTo("Successfully created!"));

            storyId = responseData.StoryId;

        }

        [Test, Order(2)]
        public void EditingStorySpoiler_WithThePreviouslyCreatedID_ShouldSucceed()
        {
            var requestData = new StoryDTO()
            {
                Title = "Modified Title",
                Description = "Modified Description",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{storyId}");
            request.AddJsonBody(requestData);

            var response = client.Execute(request, Method.Put);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData.Msg, Is.EqualTo("Successfully edited"));

        }

        [Test, Order(3)]
        public void GetAllStorySpoilers_ShouldReturnNonEmptyArray()
        {
            var request = new RestRequest("/api/Story/All");

            var response = client.Execute(request, Method.Get);
            var responseDataArray = JsonSerializer.Deserialize<ApiResponseDTO[]>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseDataArray, Is.Not.Null.And.Not.Empty);

        }

        [Test, Order(4)]
        public void DeletingStorySpoiler_WithTheCorrectId_ShouldSucceed()
        {
            var request = new RestRequest($"/api/Story/Delete/{storyId}", Method.Delete);

            var response = client.Execute(request);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That(responseData.Msg, Is.EqualTo("Deleted successfully!"));

        }

        [Test, Order(5)]
        public void CreatingNewStorySpoiler_WithoutTheRequiredFields_ShouldFail()
        {
            var requestData = new StoryDTO()
            {
                Description = "Initial Description",
                Url = ""
            };

            var request = new RestRequest("/api/Story/Create", Method.Post);
            request.AddJsonBody(requestData);

            var response = client.Execute(request);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));

        }

        [Test, Order(6)]
        public void EditingStorySpoiler_WithNonExistingID_ShouldFail()
        {
            var requestData = new StoryDTO()
            {
                Title = "Modified Title",
                Description = "Modified Description",
                Url = ""
            };

            var request = new RestRequest($"/api/Story/Edit/{fakeId}");
            request.AddJsonBody(requestData);

            var response = client.Execute(request, Method.Put);
            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.NotFound));
            Assert.That(responseData.Msg, Is.EqualTo("No spoilers..."));

        }

        [Test, Order(7)]
        public void DeletingStorySpoiler_WithNonExistingID_ShouldFail()
        {
            var request = new RestRequest($"/api/Story/Delete/{fakeId}", Method.Delete);

            var response = client.Execute(request);

            var responseData = JsonSerializer.Deserialize<ApiResponseDTO>(response.Content);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
            Assert.That(responseData.Msg, Is.EqualTo("Unable to delete this story spoiler!"));

        }

    }
}