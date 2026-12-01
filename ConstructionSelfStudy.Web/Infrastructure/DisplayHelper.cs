using ConstructionSelfStudy.Data.Models;

namespace ConstructionSelfStudy.Web.Infrastructure
{
    public static class DisplayHelper
    {
        public static string DifficultyName(int difficulty) => difficulty switch
        {
            1 => "Начинаещ",
            2 => "Средно ниво",
            3 => "Напреднал",
            _ => "Неизвестно"
        };

        public static string StatusName(ContentStatus status) => status switch
        {
            ContentStatus.Draft => "Чернова",
            ContentStatus.PendingApproval => "Чака одобрение",
            ContentStatus.Approved => "Одобрен",
            ContentStatus.Rejected => "Отказан",
            _ => status.ToString()
        };

        public static string StatusBadge(ContentStatus status) => status switch
        {
            ContentStatus.Draft => "bg-secondary",
            ContentStatus.PendingApproval => "bg-warning text-dark",
            ContentStatus.Approved => "bg-success",
            ContentStatus.Rejected => "bg-danger",
            _ => "bg-secondary"
        };
    }
}