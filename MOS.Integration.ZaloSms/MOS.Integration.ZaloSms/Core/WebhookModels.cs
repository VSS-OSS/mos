namespace MOS.Integration.ZaloSms
{
    /// <summary>
    /// Webhook payload received from OneSMS Zalo callback.
    /// This is mapped from the raw JSON body by higher layers.
    /// </summary>
    public sealed class ZaloWebhookPayload
    {
        public string ReferentId { get; set; }
        public DeliveryResult Result { get; set; }
    }

    /// <summary>
    /// Delivery result information embedded inside webhook payload.
    /// </summary>
    public sealed class DeliveryResult
    {
        public int DlvrStatus { get; set; }
        public string Message { get; set; }
    }
}
