namespace ShiftTally.Data.Development;

/// <param name="Owner">Chủ bảng, chỉ dùng để chạy migration.</param>
/// <param name="App">Tài khoản phần mềm dùng khi chạy, chịu Row-Level Security.</param>
public sealed record DevelopmentConnections(string Owner, string App);
