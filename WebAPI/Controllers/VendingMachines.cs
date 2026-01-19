using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebAPI.models;
using WebAPI.modules;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendingMachines : ControllerBase
    {
        // GET: api/<ValuesController1>
        [HttpGet]
        public IEnumerable<VendingMachine> GetMachines()
        {
            // Получаем рандомную локацию в мире
            Random rand = new Random();
            List<string> locations = new List<string>();
            for (int i = 0; i <= 10; i++)
            {
                // Широта
                double latitude = rand.NextDouble() * rand.Next(-90,90);
                // Долгота
                double longitude = rand.NextDouble() * rand.Next(-180, 180);
                // Добавляем в список
                locations.Add($"{latitude},{longitude}");
            }
            List<string> statuses = new List<string>();
            for (int j = 0; j <= 10; j++)
            {
                int randomNumber = rand.Next(1,4);
                switch(randomNumber)
                {
                    case 1:
                        statuses.Add("Active");
                        continue;
                    case 2:
                        statuses.Add("Unknown");
                        continue;
                    case 3:
                        statuses.Add("NonActive");
                        continue;
                    default:
                        statuses.Add("Active");
                        continue;
                }
            }
            // Возвращаем список
            return Enumerable.Range(0, 10).Select(index => new VendingMachine
            {
                Id = index,
                Name = util.GetRandomName(),
                Description = index.ToString(),
                Location = locations[index],
                Money = rand.Next(500,125000),
                Status = statuses[index].ToString(),
            })
            .ToArray();
        }

        // GET api/<ValuesController1>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<ValuesController1>
        [HttpPost]
        public void Post([FromBody] string value)
        {
        }

        // PUT api/<ValuesController1>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<ValuesController1>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
