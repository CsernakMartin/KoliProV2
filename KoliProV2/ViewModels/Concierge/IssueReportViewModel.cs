using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Views.Concierge; 
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Concierge
{
    public partial class IssueReportViewModel : ObservableObject
    {

        private readonly IIssueService _issueService;
        private readonly IDialogService _dialogService;
        private readonly IAuthService _authService;
        private readonly IExceptionHandler _exceptionHandler;


        [ObservableProperty]
        private bool _isLoading;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private bool _showOnlyUnresolved = true;

  
        private List<IssueReport> _allIssues = new();

        [ObservableProperty]
        private ObservableCollection<IssueReport> _issuesView = new();

        private int _searchToken = 0;

        public IssueReportViewModel(IIssueService issueService, IDialogService dialogService, IAuthService authService)
        {
            _issueService = issueService;
            _dialogService = dialogService;
            _authService = authService;

            _ = LoadDataAsync();
        }


        [RelayCommand]
        public async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var issues = await _issueService.GetAllIssuesAsync();
                _allIssues = issues.OrderByDescending(i => i.ReportedAt).ToList();
                ApplyFilterLogic();
            }
            catch (Exception ex)
            {
                await _exceptionHandler.HandleExceptionAsync(ex, "Hiba a hibajelentések betöltésekor. Kérlek próbáld újra.");
            }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task OpenAddIssueDialogAsync()
        {
            var form = new AddIssueForm();
            var result = await _dialogService.ShowAsync("Új hiba bejelentése", form, "Mentés");

            if (result == ContentDialogResult.Primary)
            {
                if (string.IsNullOrWhiteSpace(form.Location) || string.IsNullOrWhiteSpace(form.Description))
                {
                    await _dialogService.ShowAsync("Hiba", "Kérlek, add meg a helyszínt és a hiba leírását!", "Rendben");
                    return;
                }

                IsLoading = true;
                try
                {
                    var issue = new IssueReport
                    {
                        ReporterName = string.IsNullOrWhiteSpace(form.ReporterName) ? "Ismeretlen" : form.ReporterName,
                        Location = form.Location,
                        Description = form.Description,
                        RecordedBy = _authService.CurrentUser?.Username ?? "Ismeretlen portás"
                    };

                    await _issueService.RecordIssueAsync(issue);
                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    await _exceptionHandler.HandleExceptionAsync(ex, "Hiba a hiba mentésekor. Kérlek próbáld újra.");
                }
                finally { IsLoading = false; }
            }
        }

        [RelayCommand]
        public async Task ResolveIssueAsync(IssueReport selectedIssue)
        {
            if (selectedIssue == null || selectedIssue.IsResolved) return;

            bool isConfirmed = await _dialogService.ShowConfirmationAsync(
                "Hiba lezárása",
                $"Biztosan megoldottnak jelölöd a {selectedIssue.Location} szobához tartozó hibát?");

            if (isConfirmed)
            {
                IsLoading = true;
                try
                {
                    selectedIssue.IsResolved = true;

                    await _issueService.UpdateIssueAsync(selectedIssue);

                    await LoadDataAsync();
                }
                catch (Exception ex)
                {
                    await _exceptionHandler.HandleExceptionAsync(ex, "Hiba a hiba lezárásakor. Kérlek próbáld újra.");
                }
                finally { IsLoading = false; }
            }
        }

        partial void OnShowOnlyUnresolvedChanged(bool value) => ApplyFilterLogic();

        partial void OnSearchTextChanged(string value) => ExecuteSearchWithDelayAsync();

        private async void ExecuteSearchWithDelayAsync()
        {
            int currentToken = ++_searchToken;
            await Task.Delay(250);
            if (currentToken == _searchToken) ApplyFilterLogic();
        }

        private void ApplyFilterLogic()
        {
            var query = SearchText?.ToLower().Trim() ?? string.Empty;
            IEnumerable<IssueReport> filtered = _allIssues;

            if (ShowOnlyUnresolved)
            {
                filtered = filtered.Where(i => !i.IsResolved);
            }

            if (!string.IsNullOrWhiteSpace(query))
            {
                filtered = filtered.Where(i => i.Location?.ToLower().Contains(query) == true);
            }

            IssuesView = new ObservableCollection<IssueReport>(filtered.ToList());
        }
    }
}