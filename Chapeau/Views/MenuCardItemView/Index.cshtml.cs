using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;



namespace Chapeau.Pages.MenuCardItemView
{
    public class IndexModel : PageModel
    {
        private readonly IMenuItemCardViewRepository _repository;

        public IndexModel(IMenuItemCardViewRepository repository)
        {
            _repository = repository;
        }

        public List<MenuItemCardViewModel> MenuItems { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public int? CardId { get; set; }

        [BindProperty(SupportsGet = true)]
        public Category? Category { get; set; }

        public int? SelectedCardID => CardId;
        public Category? SelectedCategory => Category;

        public void OnGet()
        {
            if (CardId.HasValue && Category.HasValue)
            {
                MenuItems = _repository.GetByCardAndCategory(CardId.Value, Category.Value);
            }
            else if (CardId.HasValue)
            {
                MenuItems = _repository.GetByCardID(CardId.Value);
            }
            else if (Category.HasValue)
            {
                MenuItems = _repository.GetByCategory(Category.Value);
            }
            else
            {
                MenuItems = _repository.GetAll();
            }
        }
    }
}
