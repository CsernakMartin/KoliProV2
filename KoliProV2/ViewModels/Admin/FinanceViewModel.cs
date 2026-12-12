using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KoliProV2.Models;
using KoliProV2.Services;
using KoliProV2.Views.Admin;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace KoliProV2.ViewModels.Admin
{
    public partial class FinanceViewModel : ObservableObject
    {
        private readonly IAuthService _authService;
        private readonly IDialogService _dialogService;

        [ObservableProperty] private bool _isLoading;

        [ObservableProperty] private ObservableCollection<Transaction> _transactions = new();
        [ObservableProperty] private long _totalBalance;
        [ObservableProperty] private long _monthlyIncome;
        [ObservableProperty] private long _monthlyExpense;

        public FinanceViewModel(IAuthService authService, IDialogService dialogService)
        {
            _authService = authService;
            _dialogService = dialogService;
            _ = LoadDataAsync();
        }

        [RelayCommand]
        public async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var transTask = _authService.Db.Table<Transaction>().Get();
                var residentsTask = _authService.Db.Table<Resident>().Get();
                await Task.WhenAll(transTask, residentsTask);

                var allTrans = transTask.Result.Models;
                var residents = residentsTask.Result.Models;

                long balance = 0, currentMonthIncome = 0, currentMonthExpense = 0;
                var currentMonth = DateTime.Now.Month;
                var currentYear = DateTime.Now.Year;

                foreach (var t in allTrans)
                {
                    if (t.ResidentId.HasValue)
                        t.Payer = residents.FirstOrDefault(r => r.Id == t.ResidentId.Value);

                    if (t.Type == "Bevétel")
                    {
                        balance += t.Amount;
                        if (t.CreatedAt.Month == currentMonth && t.CreatedAt.Year == currentYear)
                            currentMonthIncome += t.Amount;
                    }
                    else if (t.Type == "Kiadás")
                    {
                        balance -= t.Amount;
                        if (t.CreatedAt.Month == currentMonth && t.CreatedAt.Year == currentYear)
                            currentMonthExpense += t.Amount;
                    }
                }

                TotalBalance = balance;
                MonthlyIncome = currentMonthIncome;
                MonthlyExpense = currentMonthExpense;

                Transactions = new ObservableCollection<Transaction>(allTrans.OrderByDescending(t => t.CreatedAt));
            }
            catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
            finally { IsLoading = false; }
        }

        [RelayCommand]
        public async Task OpenAddIncomeAsync()
        {
            await HandleNewTransaction(true);
        }

 
        [RelayCommand]
        public async Task OpenAddExpenseAsync()
        {
            await HandleNewTransaction(false);
        }

        private async Task HandleNewTransaction(bool isIncome)
        {
            IsLoading = true;
            try
            {
                var residents = await _authService.Db.Table<Resident>().Get();
                var form = new AddTransactionForm(isIncome, residents.Models);
                var title = isIncome ? "Kollégiumi díj rögzítése" : "Új kiadás/számla rögzítése";

                var result = await _dialogService.ShowAsync(title, form, "Mentés");

                if (result == ContentDialogResult.Primary)
                {
 
                    if (form.TransactionAmount <= 0)
                    {
                        await _dialogService.ShowAsync("Hiba", "Az összeg nem lehet 0 vagy negatív!", "OK");
                        return;
                    }
                    if (isIncome && form.SelectedResident == null)
                    {
                        await _dialogService.ShowAsync("Hiba", "Kérlek, válaszd ki a befizető lakót!", "OK");
                        return;
                    }

                    var newTrans = new Transaction
                    {
                        Type = isIncome ? "Bevétel" : "Kiadás",
                        Amount = form.TransactionAmount,
                        Category = string.IsNullOrWhiteSpace(form.TransactionCategory) ? "Egyéb" : form.TransactionCategory,
                        Description = form.TransactionDescription,
                        ResidentId = form.SelectedResident?.Id
                    };

                    await _authService.Db.Table<Transaction>().Insert(newTrans);
                    await LoadDataAsync(); 
                }
            }
            catch (Exception ex) { await _dialogService.ShowAsync("Hiba", ex.Message, "OK"); }
            finally { IsLoading = false; }
        }
    }
}