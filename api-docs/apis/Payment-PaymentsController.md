# Payment API - PaymentsController

Base route: `/api/Payments`

## Endpoints

- POST `/api/Payments`
  - Summary: Create a new payment
  - Body: `CreatePaymentCommand`
  - 200: `CreatePaymentResult`
  - curl:
    ```bash
    curl -X POST "$BASE_URL/api/Payments" -H "Content-Type: application/json" \
      -d '{
        "orderId": 123,
        "buyerId": "00000000-0000-0000-0000-000000000001",
        "orderNumber": "ORD-2024-0001",
        "amount": 100000,
        "currency": "VND",
        "provider": "PayOS",
        "method": "QRCode",
        "returnUrl": "https://app/return",
        "cancelUrl": "https://app/cancel",
        "metadata": {"note":"optional"}
      }'
    ```

- GET `/api/Payments/{id}`
  - Summary: Get payment by ID
  - 200: `Payment`

- GET `/api/Payments/order/{orderId}`
  - Summary: Get payment by order ID
  - 200: `Payment`

- GET `/api/Payments/buyer/{buyerId}`
  - Summary: Get all payments for a buyer
  - 200: `List<Payment>`

- POST `/api/Payments/{id}/confirm`
  - Summary: Confirm payment (internal use, webhook-triggered)
  - Body: `ConfirmPaymentRequest`
  - 200: `ConfirmPaymentResult`

## Schemas

- CreatePaymentCommand
```json
{
  "orderId": 0,
  "buyerId": "guid",
  "orderNumber": "string",
  "amount": 0,
  "currency": "VND|...",
  "provider": "PayOS|Stripe|VNPay|Momo|CashOnDelivery",
  "method": "EWallet|CreditCard|DebitCard|BankTransfer|CashOnDelivery|QRCode",
  "returnUrl": "url",
  "cancelUrl": "url",
  "metadata": {"key":"value"}
}
```

- CreatePaymentResult
```json
{ "success": true, "paymentId": "guid", "paymentUrl": "url", "errorMessage": "string|null" }
```

- ConfirmPaymentRequest
```json
{ "providerTransactionId": "string", "gatewayResponseCode": "string|null", "rawResponse": "string|null" }
```

- ConfirmPaymentResult
```json
{ "success": true, "errorMessage": "string|null" }
```

- Payment (entity)
```json
{
  "id": "guid",
  "orderId": 0,
  "buyerId": "guid",
  "orderNumber": "string",
  "amount": 0,
  "currency": "string",
  "status": "Pending|Processing|Completed|Failed|Cancelled|Expired|Refunded|PartiallyRefunded",
  "provider": "PayOS|Stripe|VNPay|Momo|CashOnDelivery",
  "method": "EWallet|CreditCard|DebitCard|BankTransfer|CashOnDelivery|QRCode",
  "paymentUrl": "string|null",
  "returnUrl": "string|null",
  "cancelUrl": "string|null",
  "expiresAt": "ISO8601|null",
  "completedAt": "ISO8601|null",
  "errorMessage": "string|null",
  "metadata": "json|null"
}
```
