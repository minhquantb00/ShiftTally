namespace ShiftTally.Data;

/// <summary>
/// Xưởng của yêu cầu đang xử lý. Lấy từ phiên đăng nhập, không bao giờ từ dữ liệu trình duyệt gửi lên.
/// </summary>
public sealed class FactoryContext
{
    public Guid? FactoryId { get; private set; }

    /// <summary>Chỉ đặt được một lần, để một yêu cầu không thể chuyển sang xưởng khác giữa chừng.</summary>
    public void SetFactory(Guid factoryId)
    {
        if (FactoryId is not null && FactoryId != factoryId)
        {
            throw new InvalidOperationException("The factory of a request cannot change.");
        }

        FactoryId = factoryId;
    }
}
