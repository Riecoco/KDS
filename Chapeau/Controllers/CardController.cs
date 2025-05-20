using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Chapeau.Controllers
{
    public class CardController : Controller
    {
        private readonly ICardRepository _menuCardRepository;
        
        public CardController(ICardRepository menuCardRepository)
        {
            _menuCardRepository = menuCardRepository;
        }
        public IActionResult Index()
        {
            List<CardModel> menuCards = _menuCardRepository.GetAll();
            return View(menuCards);
        }

        
    }
}
