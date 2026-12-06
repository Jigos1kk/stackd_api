namespace Stackd.Domain.Enums;

// Соответствует enum status_category из схемы БД.
// Порядок значений фиксирован (todo=0 ... archived=3) и используется
// при маппинге на текстовый PG enum (см. конфигурацию WorkflowStatus).
public enum StatusCategory
{
    Todo,
    InProgress,
    Done,
    Archived
}
