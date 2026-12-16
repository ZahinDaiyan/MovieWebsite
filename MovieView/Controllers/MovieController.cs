using Microsoft.AspNetCore.Mvc;
using MovieView.Models;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace MovieView.Controllers
{
    [Route("Movies")]
    public class MovieController : Controller
    {
        Uri baseAddress = new Uri("http://localhost:5278/api");
        private readonly HttpClient _httpClient;

        public MovieController(HttpClient client)
        {
            _httpClient = client;
            _httpClient.BaseAddress = baseAddress;
        }

        [Route("Index")]
        public IActionResult Index()
        {
            List<MovieViewModel> movies = new List<MovieViewModel>();
            HttpResponseMessage response = _httpClient.GetAsync($"{_httpClient.BaseAddress}/Movie").Result;

            if(response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                movies = JsonConvert.DeserializeObject<List<MovieViewModel>>(data);
            }    

            return View(movies);
        }

        [Route("Details/{id}")]
        public IActionResult Details(int id)
        {

            MovieViewModel movie = new MovieViewModel();

            HttpResponseMessage response = this._httpClient.GetAsync(_httpClient.BaseAddress + "/Movie/" + id).Result;
            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;
                movie = JsonConvert.DeserializeObject<MovieViewModel>(data);
            }
            return View(movie);
        }

        [Route("Remove/{id}")]
        [HttpDelete]
        public IActionResult Remove(int id)
        {
            HttpResponseMessage response = _httpClient.DeleteAsync($"{_httpClient.BaseAddress}/Movie/{id}").Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }


        [HttpGet]
        [Route("Edit/{id}")]
        public IActionResult Edit(int id)
        {
            MovieViewModel movie = new MovieViewModel();

            HttpResponseMessage response = _httpClient
                .GetAsync($"{_httpClient.BaseAddress}/Movie/{id}").Result;

            if (response.IsSuccessStatusCode)
            {
                var data = response.Content.ReadAsStringAsync().Result;

                movie = JsonConvert.DeserializeObject<MovieViewModel>(data);
            }
            else
            {
                return NotFound();
            }

            return View(movie);
        }

        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, MovieViewModel movie)
        {
            HttpResponseMessage response = _httpClient
                .PutAsJsonAsync($"{_httpClient.BaseAddress}/Movie/{id}", movie).Result;

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }

            ViewData["Error"] = response.Content.ReadAsStringAsync().Result;

            return View(movie);
        }

        [Route("Create")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [Route("Create")]
        public IActionResult Create(MovieViewModel movie)
        {
            // string data = JsonConvert.SerializeObject(game);
            HttpResponseMessage response = _httpClient.PostAsJsonAsync($"{_httpClient.BaseAddress}/Movie", movie).Result;
            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View(movie);
        }

    }
}
