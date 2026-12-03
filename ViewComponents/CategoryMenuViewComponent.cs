using Microsoft.AspNetCore.Mvc;
using Tutorial.Repository;

namespace Tutorial.ViewComponents;

public class CategoryMenuViewComponent : ViewComponent
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryMenuViewComponent(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }

    public IViewComponentResult Invoke(bool useAjax = false)
    {
        ViewBag.UseAjax = useAjax;
        var categories = _categoryRepository.GetAll();
        return View(categories);
    }
}
