using Microsoft.AspNetCore.Mvc;
using System;
using System.Text;
using System.Globalization;

namespace Random_numbers_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RandomN : Controller
    {
        private readonly Random _random = new Random();
        [HttpGet("Random")]
        public IActionResult GetRandom([FromQuery] int? min, [FromQuery] int? max)
        {
            if (min.HasValue && max.HasValue)
            {
                if (min > max)
                {
                    return BadRequest(new { error = "El valor de min no puede ser mayor que max." });
                }
                var result = _random.Next(min.Value, max.Value + 1);
                return Ok(new { result });
            }
            var randomValue = _random.Next();
            return Ok(new { result = randomValue });
        }
        [HttpGet("decimal")]
        public IActionResult Getdecimal()
        {
            var randomValue = _random.NextDouble();
            return Ok(new { result = randomValue });
        }
        [HttpGet("string")]
        public IActionResult GetRandomString([FromQuery] int length = 8)
        {
            if (length < 1 || length > 1024)
            {
                return BadRequest(new { error = "El parámetro length debe estar entre 1 y 1024." });
            }
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var sb = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                sb.Append(chars[_random.Next(chars.Length)]);
            }
            return Ok(new { result = sb.ToString() });
        }
        
        [HttpPost("custom")]
        public IActionResult GetCustomRandom([FromBody] CustomRandomRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Type))
            {
                return BadRequest(new { error = "Debe especificar un tipo válido (number, decimal o string)." });
            }


            switch (request.Type.ToLower())
            {
                case "number":
                    if (request.Min.HasValue && request.Max.HasValue)
                    {
                        if (request.Min > request.Max)
                        {
                            return BadRequest(new { error = "El valor de min no puede ser mayor que max." });
                        }
                        var numberResult = _random.Next(request.Min.Value, request.Max.Value + 1);
                        return Ok(new { result = numberResult });
                    }
                    return Ok(new { result = _random.Next() });


                case "decimal":
                    int decimals = request.Decimals ?? 2;
                    double value = _random.NextDouble();
                    string formatted = Math.Round(value, decimals).ToString($"F{decimals}", CultureInfo.InvariantCulture);
                    return Ok(new { result = formatted });


                case "string":
                    int length = request.Length ?? 8;
                    if (length < 1 || length > 1024)
                    {
                        return BadRequest(new { error = "El parámetro length debe estar entre 1 y 1024." });
                    }
                    const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
                    var sb = new StringBuilder();
                    for (int i = 0; i < length; i++)
                    {
                        sb.Append(chars[_random.Next(chars.Length)]);
                    }
                    return Ok(new { result = sb.ToString() });


                default:
                    return BadRequest(new { error = "Tipo no soportado. Use: number, decimal o string." });
            }
        }
    }
    public class CustomRandomRequest
    {
        public string Type { get; set; }
        public int? Min { get; set; }
        public int? Max { get; set; }
        public int? Decimals { get; set; }
        public int? Length { get; set; }
    }
}