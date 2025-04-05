using System.Text.Json.Serialization;
using Newtonsoft.Json;

namespace AbanPay.Domain.Entities;

public partial class PanelAccount
{
    public int Id { get; set; }

    public short? Code { get; set; }

    public short Ban { get; set; }

    public short Rank { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
    
    public virtual ICollection<PanelOrder>? PanelOrders { get; set; }

    public ICollection<PanelPayment>? PanelPayments { get; set; }

    public PanelProfile? PanelProfile { get; set; }

    public ICollection<PanelReservation>? PanelReservations { get; set; }

    public ICollection<PanelSurvey>? PanelSurveys { get; set; }

    [System.Text.Json.Serialization.JsonIgnore]
    public PanelTelegramuser? PanelTelegramuser { get; set; }

    public ICollection<PanelTransaction>? PanelTransactions { get; set; }

    public ICollection<PanelWallet>? PanelWallets { get; set; }
}
