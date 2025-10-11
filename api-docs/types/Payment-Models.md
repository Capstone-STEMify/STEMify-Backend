# Payment Service Types

## Enums

- PaymentProvider: `PayOS|Stripe|VNPay|Momo|CashOnDelivery`
- PaymentMethod: `EWallet|CreditCard|DebitCard|BankTransfer|CashOnDelivery|QRCode`
- PaymentStatus: `Pending|Processing|Completed|Failed|Cancelled|Expired|Refunded|PartiallyRefunded`

## Commands/Results

- CreatePaymentCommand / CreatePaymentResult
```json
{
  "orderId": 0,
  "buyerId": "guid",
  "orderNumber": "string",
  "amount": 0,
  "currency": "string",
  "provider": "PaymentProvider",
  "method": "PaymentMethod",
  "returnUrl": "url",
  "cancelUrl": "url",
  "metadata": {"key":"value"}
}
```
```json
{ "success": true, "paymentId": "guid", "paymentUrl": "url", "errorMessage": "string|null" }
```

- ConfirmPaymentCommand / ConfirmPaymentResult
```json
{ "paymentId": "guid", "providerTransactionId": "string", "gatewayResponseCode": "string|null", "rawResponse": "string|null" }
```
```json
{ "success": true, "errorMessage": "string|null" }
```

## Entities

- Payment
```json
{
  "id": "guid",
  "orderId": 0,
  "buyerId": "guid",
  "orderNumber": "string",
  "amount": 0,
  "currency": "string",
  "status": "PaymentStatus",
  "provider": "PaymentProvider",
  "method": "PaymentMethod",
  "paymentUrl": "string|null",
  "returnUrl": "string|null",
  "cancelUrl": "string|null",
  "expiresAt": "ISO8601|null",
  "completedAt": "ISO8601|null",
  "errorMessage": "string|null",
  "metadata": "json|null"
}
```
