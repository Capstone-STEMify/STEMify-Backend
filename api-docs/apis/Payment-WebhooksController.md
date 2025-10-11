# Payment API - WebhooksController

Base route: `/api/Webhooks`

## Endpoints

- POST `/api/Webhooks/payos`
  - Summary: PayOS webhook handler
  - Auth: Provider signature in payload
  - Behavior: Verifies signature, finds payment by provider transaction ID, confirms or updates status, publishes domain events
  - 200: `{ "success": true, "message": "Webhook processed" }`

- POST `/api/Webhooks/stripe`
  - Summary: Stripe webhook handler
  - Status: TODO - placeholder
  - 200: `{ "message": "Webhook received" }`

## Notes
- Signature verification is required for PayOS; signature is in payload field `signature`.
- Side effects: Payment status updates, event publication for downstream services.
