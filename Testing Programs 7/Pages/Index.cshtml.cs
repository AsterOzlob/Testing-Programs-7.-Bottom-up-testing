using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Testing_Programs_7.Models;
using Testing_Programs_7.Services;

namespace Testing_Programs_7.Pages;

public class IndexModel : PageModel
{
    private readonly BottomUpTester _tester;

    public IndexModel()
    {
        _tester = new BottomUpTester();
    }

    [BindProperty]
    public TestViewModel ViewModel { get; set; } = new TestViewModel();

    public List<TestData> TestCases { get; set; } = new List<TestData>();

    public void OnGet()
    {
        InitializeTestCases();
    }

    public IActionResult OnPost()
    {
        InitializeTestCases();
        ViewModel.TestResults = TestCases
            .Select(testCase => _tester.ExecuteTest(testCase))
            .ToList();
        return Page();
    }

    private void InitializeTestCases()
    {
        TestCases = new List<TestData>
        {
            new TestData { 
                TestName = "Тест 1: Смешанные значения", 
                Array = new int[] { 3, -5, 2, 0, -1, 4, 0, 6 } 
            },
            new TestData { 
                TestName = "Тест 2: Без нулей", 
                Array = new int[] { 1, -2, 3, -4, 5 } 
            },
            new TestData { 
                TestName = "Тест 3: Один ноль в начале", 
                Array = new int[] { 0, 2, -3, 4, -5 } 
            },
            new TestData { 
                TestName = "Тест 4: Все положительные", 
                Array = new int[] { 1, 2, 3, 4, 5 } 
            },
            new TestData { 
                TestName = "Тест 5: С отрицательными", 
                Array = new int[] { -3, -1, -7, -2, -5 } 
            }
        };
    }
}