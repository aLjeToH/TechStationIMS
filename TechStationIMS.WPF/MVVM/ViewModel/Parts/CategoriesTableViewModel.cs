using System.Collections.ObjectModel;
using System.Windows.Input;
using TechStationIMS.WPF.Core;
using TechStationIMS.WPF.MVVM.Model;
using TechStationIMS.WPF.MVVM.ViewModel.Modal;
using TechStationIMS.WPF.Services;

namespace TechStationIMS.WPF.MVVM.ViewModel.Parts
{
    public class CategoriesTableViewModel : Core.ViewModel
    {
        private readonly IModalNavigationService _modalNavigation;
        private readonly ILoadDataService _loadDataService;
        private readonly ICodeByNameService _codeByNameService;
        private readonly IFilterService _filterService;
        private readonly IUpdateDataService _updateDataService;
        private readonly IDeleteDataService _deleteDataService;
        private ObservableCollection<Part_category> _categories = new ObservableCollection<Part_category>();
        private ObservableCollection<Part_category> _categoriesStore = new ObservableCollection<Part_category>();
        private string _filter;
        private bool _isEmpty;
        private Part_category _selectedCategory;
        private bool _isButtonsVisible;
        public bool IsButtonsVisible
        {
            get => _isButtonsVisible;
            set
            {
                _isButtonsVisible = value;
                OnPropertyChanged(nameof(IsButtonsVisible));
            }
        }
        public bool IsEmpty
        {
            get => _isEmpty;
            set
            {
                _isEmpty = value;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }
        public ObservableCollection<Part_category> Categories
        {
            get => _categories;
            set
            {
                _categories = value;
                OnPropertyChanged(nameof(Categories));
            }
        }
        public string? Filter
        {
            get => _filter;
            set
            {
                _filter = value;
                OnPropertyChanged(nameof(Filter));
                _ = FilterCategoriesAsync();
            }
        }
        public Part_category SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                _selectedCategory = value;
                OnPropertyChanged(nameof(SelectedCategory));
                CommandManager.InvalidateRequerySuggested();
            }
        }

        // Command to open the Add Category Form
        public RelayCommand OpenAddCategoryFormCommand { get; set; }
        // Command to open the Edit Category Form
        public RelayCommand OpenEditCategoryFormCommand { get; set; }
        // Command to open the Delete Category Form
        public RelayCommand OpenDeleteCategoryFormCommand { get; set; }
        // Command to filter
        public RelayCommand FilterCategoriesCommand { get; set; }
        // Command to clear filter textbox
        public RelayCommand ClearFilterCommand { get; set; }

        public CategoriesTableViewModel(ILoadDataService loadDataService,
                                        IFilterService filterService,
                                        IModalNavigationService modalNavigation,
                                        IUpdateDataService updateDataService,
                                        IDeleteDataService deleteDataService,
                                        ICodeByNameService codeByNameService)
        {
            _modalNavigation = modalNavigation;
            _loadDataService = loadDataService;
            _filterService = filterService;
            _updateDataService = updateDataService;
            _deleteDataService = deleteDataService;
            _codeByNameService = codeByNameService;

            _modalNavigation.ModalClosed += OnModalClosed;
            Mediator.Instance.UserAuthenticated += OnUserAuthenticated;


            OpenAddCategoryFormCommand = new RelayCommand(o => _modalNavigation.ShowModal<AddCategoryFormViewModel>(280, 600), o => true);
            FilterCategoriesCommand = new RelayCommand(o => FilterCategoriesAsync(), o => true);
            OpenEditCategoryFormCommand = new RelayCommand(o => OpenEditCategoryForm(), o => SelectedCategory != null);
            OpenDeleteCategoryFormCommand = new RelayCommand(o => OpenDeleteCategoryForm(), o => SelectedCategory != null);
            ClearFilterCommand = new RelayCommand(o => Filter = null, o => Filter != null);

            _ = LoadCategoriesAsync();
        }

        private void OnUserAuthenticated(string login)
        {
            if (login == "mechanic")
            {
                IsButtonsVisible = false;
            }
            if (login == "operator")
            {
                IsButtonsVisible = true;
            }
            if (login == "manager")
            {
                IsButtonsVisible = false;
            }
            if (login == "admin")
            {

                IsButtonsVisible = true;
            }
        }

        private async Task LoadCategoriesAsync()
        {
            var categoriesList = await _loadDataService.GetPartCategoriesAsync();
            Categories = new ObservableCollection<Part_category>(categoriesList);
            _categoriesStore = Categories;

            IsEmpty = !Categories.Any();
        }

        private async Task FilterCategoriesAsync()
        {
            var filteredCategories = await Task.Run(() => _categoriesStore.AsEnumerable());

            filteredCategories = await Task.Run(() => _filterService.ApplyCategoriesFilter(filteredCategories, Filter));

            Categories = new ObservableCollection<Part_category>(filteredCategories);

            IsEmpty = !Categories.Any();
        }

        private void OpenEditCategoryForm()
        {
            if (SelectedCategory == null) return;

            var editViewModel = new EditCategoryFormViewModel(_modalNavigation, _updateDataService, _loadDataService, _codeByNameService)
            {
                CategoryCode = SelectedCategory.Category_code,
                CategoryName = SelectedCategory.Category_name,
                SelectedZone = SelectedCategory.Zone_name
            };

            _modalNavigation.ShowModal(280, 600, editViewModel);
        }

        private void OpenDeleteCategoryForm()
        {
            if (SelectedCategory == null) return;

            var deleteViewModel = new DeleteFormViewModel(_modalNavigation, _deleteDataService)
            {
                CategoryToDelete = SelectedCategory,
                Message = "Ви впевнені, що хочете видалити цю категорію?"
            };

            _modalNavigation.ShowModal(200, 300, deleteViewModel);
        }

        private async void OnModalClosed(object sender, EventArgs e)
        {
            await LoadCategoriesAsync();
        }
    }
}
