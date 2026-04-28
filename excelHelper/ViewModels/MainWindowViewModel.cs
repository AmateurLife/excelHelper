using Prism.Mvvm;
using Prism.Regions;

namespace excelHelper.ViewModels
{
    public class MainWindowViewModel : BindableBase
    {
        private string _title = "Excel Helper";
        public string Title
        {
            get { return _title; }
            set { SetProperty(ref _title, value); }
        }

        public MainWindowViewModel(IRegionManager regionManager)
        {
            regionManager.RegisterViewWithRegion("ContentRegion", typeof(Views.ExcelTemplateView));
        }
    }
}
