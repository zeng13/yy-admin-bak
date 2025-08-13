using System.Collections;
using System.Collections.ObjectModel;
using Prism.Commands;
using Prism.Mvvm;
using HandyControl.Controls;
using System.Windows.Controls;
using System.Windows;

namespace YY.Admin.ViewModels.Base
{
    public abstract class BaseDataGridViewModel : BindableBase, INavigationAware
    {
        // 分页属性
        private int _currentPage = 1;
        public int CurrentPage
        {
            get => _currentPage;
            set => SetProperty(ref _currentPage, value);
        }

        private int _pageSize = 20;
        public int PageSize
        {
            get => _pageSize;
            set
            {
                SetProperty(ref _pageSize, value);
                RefreshData();
            }
        }

        private int _totalItems;
        public int TotalItems
        {
            get => _totalItems;
            set
            {
                SetProperty(ref _totalItems, value);
                RaisePropertyChanged(nameof(TotalPages));
            }
        }

        public int TotalPages => (TotalItems + PageSize - 1) / PageSize;

        // 数据列表
        private ObservableCollection<object> _dataList = new();
        public ObservableCollection<object> DataList
        {
            get => _dataList;
            set => SetProperty(ref _dataList, value);
        }

        // 选中项 - 使用IList接口
        private IList _selectedItems = new List<object>();
        public IList SelectedItems
        {
            get => _selectedItems;
            set => SetProperty(ref _selectedItems, value);
        }

        // 工具栏内容
        private object _toolbarContent;
        public object ToolbarContent
        {
            get => _toolbarContent;
            set => SetProperty(ref _toolbarContent, value);
        }

        // 命令
        public DelegateCommand RefreshCommand { get; }
        public DelegateCommand AddCommand { get; }
        public DelegateCommand EditCommand { get; }
        public DelegateCommand DeleteCommand { get; }
        public DelegateCommand DeleteSelectedCommand { get; }
        public DelegateCommand PageChangedCommand { get; }

        protected BaseDataGridViewModel()
        {
            // 初始化命令
            RefreshCommand = new DelegateCommand(RefreshData);
            AddCommand = new DelegateCommand(AddItem);
            EditCommand = new DelegateCommand(EditItem, CanEditItem);
            DeleteCommand = new DelegateCommand(DeleteItem, CanDeleteItem);
            DeleteSelectedCommand = new DelegateCommand(DeleteSelected, CanDeleteSelected);
            PageChangedCommand = new DelegateCommand(RefreshData);

            // 创建默认工具栏
            CreateDefaultToolbar();
        }

        // 创建默认工具栏
        private void CreateDefaultToolbar()
        {
            var toolbar = new StackPanel { Orientation = Orientation.Horizontal };

            toolbar.Children.Add(new Button
            {
                Content = "新增",
                Command = AddCommand,
                Style = (Style)Application.Current.FindResource("ButtonPrimary"),
                Width = 80
            });

            toolbar.Children.Add(new Button
            {
                Content = "编辑",
                Command = EditCommand,
                Style = (Style)Application.Current.FindResource("ButtonWarning"),
                Width = 80,
                Margin = new Thickness(10, 0, 0, 0)
            });

            toolbar.Children.Add(new Button
            {
                Content = "删除",
                Command = DeleteCommand,
                Style = (Style)Application.Current.FindResource("ButtonDanger"),
                Width = 80,
                Margin = new Thickness(10, 0, 0, 0)
            });

            toolbar.Children.Add(new Button
            {
                Content = "批量删除",
                Command = DeleteSelectedCommand,
                Style = (Style)Application.Current.FindResource("ButtonDanger"),
                Width = 100,
                Margin = new Thickness(10, 0, 0, 0)
            });

            toolbar.Children.Add(new Button
            {
                Content = "刷新",
                Command = RefreshCommand,
                Style = (Style)Application.Current.FindResource("ButtonInfo"),
                Width = 80,
                Margin = new Thickness(20, 0, 0, 0)
            });

            ToolbarContent = toolbar;
        }

        // 抽象方法 - 由子类实现
        protected abstract void RefreshData();
        protected abstract void AddItem();
        protected abstract void EditItem();
        protected abstract void DeleteItem();
        protected abstract void DeleteSelected();

        // 可重写的方法 - 提供默认实现
        protected virtual bool CanEditItem() => SelectedItems?.Count == 1;
        protected virtual bool CanDeleteItem() => SelectedItems?.Count == 1;
        protected virtual bool CanDeleteSelected() => SelectedItems?.Count > 0;

        // 刷新命令状态
        protected void RefreshCommands()
        {
            EditCommand.RaiseCanExecuteChanged();
            DeleteCommand.RaiseCanExecuteChanged();
            DeleteSelectedCommand.RaiseCanExecuteChanged();
        }

        #region 导航接口实现
        public virtual void OnNavigatedTo(NavigationContext navigationContext)
        {
            if (navigationContext.Parameters.ContainsKey("refresh"))
            {
                RefreshData();
            }
        }

        public virtual bool IsNavigationTarget(NavigationContext navigationContext) => true;
        public virtual void OnNavigatedFrom(NavigationContext navigationContext) { }
        #endregion
    }
}