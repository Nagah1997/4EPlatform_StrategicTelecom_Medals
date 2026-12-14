namespace Domain.Enums
{
    public enum State
    {
        NotDeleted,
        Deleted
    }
    public enum StatusEnum
    {
        FailedToSave,
        SavedSuccessfully,
        Exception,
        Success,
        Failed,
        FailedToFindTheObject,
        AlreadyExisting
    }
    public enum Giving_time
    {
        Monthly,
        Quarterly,
        Semi_annual,
        Annually

    }
    public enum Notification
    {
        System,
        Email,
        SystemAndEmail

    }
    public enum Avalible_for
    {
        user,
        org
    }

    public enum SateMedal
    {
        Finsh,
        Inpprogress,
    }
}


