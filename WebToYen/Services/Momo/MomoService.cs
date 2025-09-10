using Azure.Core;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Options;
using Newtonsoft.Json;
using RestSharp;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using WebToYen.Models;
using WebToYen.Models.Momo;

namespace WebToYen.Services.Momo
{
    public class MomoService : IMomoService
    {
        private readonly IOptions<MomoOptionModel> _options;

        public MomoService(IOptions<MomoOptionModel> options)
        {
            _options = options;
        }


        // Hàm tạo request tới MoMo
        //public async Task<MomoCreatePaymentResponseModel> CreatePaymentAsync(OrderInfo model )
        //{
        //    model.OrderId = DateTime.UtcNow.Ticks.ToString();
        //    model.OrderInfomation = "Khách hàng: " + model.FullName + ". Nội dung: " + model.OrderInfomation;

        //    var requestId = DateTimeOffset.Now.ToUnixTimeMilliseconds().ToString();

        //    var rawData =
        //         $"partnerCode = {_options.Value.PartnerCode}" +
        //         $"&accessKey = {_options.Value.AccessKey}" +
        //         $"&requestId = {model.OrderId}" +
        //         $"&amount = {model.Amount}" +
        //         $"&orderId = {model.OrderId}" +
        //         $"&orderInfo = {model.OrderInfomation}" +
        //         $"&returnUrl = {_options.Value.ReturnUrl}" +
        //         $"&notifyUrl = {_options.Value.NotifyUrl}" +
        //         $"&extraData = ";




        //    var signature = ComputeHmaSha256(rawData, _options.Value.SecretKey);

        //    var client = new RestClient(_options.Value.MomoApiUrl);
        //    var request = new RestRequest() { Method = Method.Post };
        //    request.AddHeader("Content-Type", "application/json; charset=UTF-8");


        //    var requestData = new
        //    {
        //        accessKey = _options.Value.AccessKey,
        //        partnerCode = _options.Value.PartnerCode,
        //        requestType = _options.Value.RequestType,
        //        notifyUrl = _options.Value.NotifyUrl,
        //        returnUrl = _options.Value.ReturnUrl,
        //        orderId = model.OrderId,
        //        amount = model.Amount.ToString(),
        //        orderInfo = model.OrderInfomation,
        //        requestId = model.OrderId,
        //        extraData = "",
        //        signature = signature

        //    };

        //    request.AddParameter("application/json", JsonConvert.SerializeObject(requestData), ParameterType.RequestBody);

        //    var response = await client.ExecuteAsync(request);
        //    Console.WriteLine("MoMo response: " + response.Content);
        //    var momoResponse = JsonConvert.DeserializeObject<MomoCreatePaymentResponseModel>(response.Content);
        //    return momoResponse;


        //}


        //public async Task<MomoCreatePaymentResponseModel> CreatePaymentAsync(OrderInfo model)
        //{
        //    model.OrderId = DateTime.UtcNow.Ticks.ToString();
        //    var requestId = Guid.NewGuid().ToString();
        //    model.OrderInfomation = "Khách hàng: " + model.FullName + ". Nội dung: " + model.OrderInfomation;


        //    var rawData =
        //        $"accessKey={_options.Value.AccessKey}" +
        //        $"&amount={model.Amount}" +
        //        $"&extraData=" +
        //        $"&ipnUrl={_options.Value.IpnUrl}" +
        //        $"&orderId={model.OrderId}" +
        //        $"&orderInfo={model.OrderInfomation}" +
        //        $"&partnerCode={_options.Value.PartnerCode}" +
        //        $"&redirectUrl={_options.Value.ReturnUrl}" +
        //        $"&requestId={requestId}" +
        //        $"&requestType={_options.Value.RequestType}";

        //    var signature = ComputeHmaSha256(rawData, _options.Value.SecretKey);

        //    var client = new RestClient(_options.Value.MomoApiUrl);
        //    var request = new RestRequest() { Method = Method.Post };
        //    request.AddHeader("Content-Type", "application/json; charset=UTF-8");

        //    var requestData = new
        //    {
        //        partnerCode = _options.Value.PartnerCode,
        //        partnerName = "Test",               // ✅ thêm
        //        storeId = "MomoTestStore",          // ✅ thêm
        //        requestId = requestId,
        //        amount = model.Amount.ToString(),
        //        orderId = model.OrderId,
        //        orderInfo = model.OrderInfomation,
        //        redirectUrl = _options.Value.ReturnUrl,
        //        ipnUrl = _options.Value.IpnUrl,
        //        lang = "vi",
        //        extraData = "",
        //        requestType = _options.Value.RequestType,
        //        signature = signature
        //    };

        //    request.AddParameter("application/json", JsonConvert.SerializeObject(requestData), ParameterType.RequestBody);

        //    var response = await client.ExecuteAsync(request);

        //    Console.WriteLine("======= MoMo API Response =======");
        //    Console.WriteLine("Status Code: " + response.StatusCode);
        //    Console.WriteLine("Is Successful: " + response.IsSuccessful);
        //    Console.WriteLine("Error Message: " + response.ErrorMessage);
        //    Console.WriteLine("Response Content: " + response.Content);
        //    Console.WriteLine("======= END =======");

        //    if (string.IsNullOrEmpty(response.Content))
        //    {
        //        return null;
        //    }

        //    var momoResponse = JsonConvert.DeserializeObject<MomoCreatePaymentResponseModel>(response.Content);
        //    return momoResponse;
        //}
        public async Task<MomoCreatePaymentResponseModel> CreatePaymentAsync(MomoOrderInfo model)
        {
            model.OrderId = DateTime.UtcNow.Ticks.ToString();
            var requestId = Guid.NewGuid().ToString();

            string partnerCode = _options.Value.PartnerCode;
            string accessKey = _options.Value.AccessKey;
            string secretKey = _options.Value.SecretKey;
            string ipnUrl = model.NotifyUrl ?? _options.Value.IpnUrl;
            string redirectUrl = model.ReturnUrl ?? _options.Value.ReturnUrl;
            string requestType = _options.Value.RequestType;
            string extraData = "";

            string rawData =
                $"accessKey={accessKey}" +
                $"&amount={model.Amount}" +
                $"&extraData={extraData}" +
                $"&ipnUrl={ipnUrl}" +
                $"&orderId={model.OrderId}" +
                $"&orderInfo={model.OrderInfo}" +
                $"&partnerCode={partnerCode}" +
                $"&redirectUrl={redirectUrl}" +
                $"&requestId={requestId}" +
                $"&requestType={requestType}";

            string signature = ComputeHmaSha256(rawData, secretKey);

            var requestData = new
            {
                partnerCode = partnerCode,
                requestId = requestId,
                amount = model.Amount,
                orderId = model.OrderId,
                orderInfo = model.OrderInfo,
                redirectUrl = redirectUrl,
                ipnUrl = ipnUrl,
                lang = "vi",
                extraData = extraData,
                requestType = requestType,
                signature = signature
            };

            string jsonBody = JsonConvert.SerializeObject(requestData);
            Console.WriteLine("REQUEST BODY: " + jsonBody);

            var client = new RestClient(_options.Value.MomoApiUrl);
            var request = new RestRequest { Method = Method.Post };
            request.AddHeader("Content-Type", "application/json; charset=UTF-8");
            request.AddParameter("application/json", jsonBody, ParameterType.RequestBody);

            var response = await client.ExecuteAsync(request);

            Console.WriteLine("======= MoMo API Response =======");
            Console.WriteLine(response.Content);
            Console.WriteLine("======= END =======");

            if (string.IsNullOrEmpty(response.Content))
            {
                return null;
            }

            return JsonConvert.DeserializeObject<MomoCreatePaymentResponseModel>(response.Content);
        }

        public async Task<MomoExecuteResponseModel> PaymentExecuteAsync(IQueryCollection collection)
        {
            var amount = collection.First(s => s.Key == "amount").Value.ToString();
            var orderInfo = collection.First(s => s.Key == "orderInfo").Value;
            var orderId = collection.First(s => s.Key == "orderId").Value;

            return new MomoExecuteResponseModel()
            {
                Amount = amount,
                OrderId = orderId,
                OrderInfo = orderInfo

            };
        }



        //ma hoa secretKey
        private string ComputeHmaSha256(string message,string secretKey)
        {
            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var messageBytes = Encoding.UTF8.GetBytes(message);

            byte[] hashBytes;

            using (var hmac = new HMACSHA256(keyBytes))
            {
                hashBytes = hmac.ComputeHash(messageBytes);
            }
            var hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            return hashString;

        }

    }

}

