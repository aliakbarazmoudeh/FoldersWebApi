namespace AbanPay.Domain.Enums;

public enum TransactionHeaderStatus
{
    PayerPending = 0,
    PayerFailed = 1,
    PayerCompleted = 2,
    PayerCancel = 3,
    PayeePending = 4,
    PayeeFailed = 5,
    PayeeCompleted = 6,
    PayeeCancel = 7
}
