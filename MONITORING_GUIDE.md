# STEMify Monitoring & Observability Guide

## Table of Contents
1. [Overview](#overview)
2. [Architecture](#architecture)
3. [Metrics](#metrics)
4. [Dashboards](#dashboards)
5. [Alerts](#alerts)
6. [Best Practices](#best-practices)
7. [Troubleshooting](#troubleshooting)

## Overview

STEMify uses a comprehensive monitoring stack based on industry best practices and OpenTelemetry standards:

- **Prometheus**: Metrics collection and storage
- **Grafana**: Metrics visualization and dashboards
- **OpenTelemetry Collector**: Telemetry data collection and processing
- **AlertManager**: Alert routing and notification management

### Key Features
- ✅ **Low-cardinality metrics** to prevent cardinality explosion
- ✅ **Domain-specific metrics** organized by service
- ✅ **SLA/SLO tracking** with error budget monitoring
- ✅ **Security monitoring** with failed login and suspicious activity detection
- ✅ **Business metrics** tracking orders, payments, and user engagement
- ✅ **Comprehensive alerting** with runbook integration

## Architecture

```
┌─────────────────┐
│  .NET Services  │ ──► Emit OpenTelemetry Metrics
└─────────────────┘
         │
         ▼
┌──────────────────────┐
│ OpenTelemetry        │ ──► Collect & Process
│ Collector            │
└──────────────────────┘
         │
         ▼
┌──────────────────────┐
│ Prometheus           │ ──► Store & Query
└──────────────────────┘
         │
         ├──► AlertManager ──► Notifications
         │
         └──► Grafana ──► Dashboards
```

### Access URLs (when running via Aspire AppHost)
- **Grafana**: http://localhost:3000 (admin/admin)
- **Prometheus**: http://localhost:9090
- **AlertManager**: http://localhost:9093

## Metrics

### Naming Conventions

All metrics follow OpenTelemetry semantic conventions:

```
{service}.{component}.{metric_name}.{unit}
```

Examples:
- `identity.login.attempts.total` - Total login attempts
- `payment.processing.duration` - Payment processing duration in seconds
- `order.orders.pending` - Current number of pending orders

### Metric Types

1. **Counter**: Monotonically increasing value (e.g., total requests)
   ```csharp
   IdentityMetrics.LoginAttempts.Add(1,
       new KeyValuePair<string, object?>("method", "google"),
       new KeyValuePair<string, object?>("status", "success"));
   ```

2. **Histogram**: Distribution of values (e.g., request duration)
   ```csharp
   PaymentMetrics.PaymentDuration.Record(duration.TotalSeconds,
       new KeyValuePair<string, object?>("payment_method", "vnpay"),
       new KeyValuePair<string, object?>("status", "success"));
   ```

3. **Gauge**: Current value (e.g., active connections)
   ```csharp
   OrderMetrics.SetPendingOrdersCountProvider(() => GetPendingCount());
   ```

### Metrics by Service

#### Identity Service
- `identity.login.attempts.total` - Login attempts by method and status
- `identity.users.registrations.total` - User registrations by role
- `identity.tokens.generated.total` - Token generations by type
- `identity.security.events.total` - Security events by type
- `identity.bulk.invitation.jobs.total` - Bulk invitation jobs by status

#### Order Service
- `order.orders.created.total` - Orders created by type
- `order.orders.completed.total` - Orders completed
- `order.orders.cancelled.total` - Orders cancelled by reason
- `order.saga.transactions.total` - Saga transactions
- `order.saga.compensations.total` - Saga compensations

#### Payment Service
- `payment.transactions.total` - Payment transactions by method and status
- `payment.amount.total` - Payment amount in VND
- `payment.gateway.api.calls.total` - Gateway API calls
- `payment.suspicious.attempts.total` - Suspicious payment attempts

#### Notification Service
- `notification.sent.total` - Notifications sent by type and status
- `notification.email.sent.total` - Emails sent by type
- `notification.sms.sent.total` - SMS messages sent
- `notification.push.sent.total` - Push notifications sent

#### RabbitMQ
- `rabbitmq.messages.published.total` - Messages published
- `rabbitmq.messages.consumed.total` - Messages consumed by status
- `rabbitmq.queue.depth` - Current queue depth
- `rabbitmq.connection.status` - Connection status (1=connected, 0=disconnected)

#### Classroom Service
- `classroom.classrooms.created.total` - Classrooms created
- `classroom.enrollments.total` - Student enrollments
- `classroom.assignments.created.total` - Assignments created
- `classroom.sessions.started.total` - Sessions started

### Label Best Practices

✅ **DO**: Use low-cardinality labels
```csharp
// Good - limited set of values
"payment_method" → ["vnpay", "momo", "paypal"]
"status" → ["success", "failed", "pending"]
```

❌ **DON'T**: Use high-cardinality labels
```csharp
// Bad - unbounded values
"user_id" → ["uuid1", "uuid2", ...] // Millions of possibilities
"order_id" → ["order1", "order2", ...] // Unbounded
```

## Dashboards

### Available Dashboards

1. **ASP.NET Core** (`aspnetcore.json`)
   - Request duration percentiles (p50-p99.9)
   - Error rates (4XX, 5XX)
   - Active connections and requests
   - Top requested endpoints
   - Top exception endpoints

2. **Business Metrics** (`business-metrics-v2.json`)
   - Overview: Users, orders, revenue, classrooms
   - Identity & Authentication metrics
   - Orders & Payments tracking
   - Classroom & Learning analytics
   - Notification delivery stats

3. **RabbitMQ Monitoring** (`rabbitmq.json`)
   - Message throughput
   - Queue depth and age
   - Processing duration
   - Error rates and dead letters
   - Consumer health

4. **Security Monitoring** (`security-monitoring.json`)
   - Failed login tracking
   - Account lockouts
   - Security events
   - Suspicious payment attempts
   - Token validation failures

5. **SLA/SLO Monitoring** (`sla-slo.json`)
   - Service availability (99.9% SLO)
   - Request latency (p95 < 500ms SLO)
   - Error budget tracking
   - Payment success rate (99.5% SLO)
   - Order completion rate (95% SLO)
   - Message processing success (99% SLO)

### Dashboard Navigation

```
Grafana Home
├── General
│   ├── ASP.NET Core (Infrastructure)
│   ├── STEMify Business Metrics (Business KPIs)
│   └── SLA/SLO Monitoring (Reliability)
├── Infrastructure
│   └── RabbitMQ Monitoring
└── Security
    └── Security Monitoring
```

### Creating Custom Dashboards

1. Navigate to Grafana → Dashboards → New Dashboard
2. Add panel with Prometheus data source
3. Use PromQL queries to visualize metrics
4. Save dashboard in `config/grafana/dashboards/`

Example PromQL queries:
```promql
# Request rate
rate(http_server_request_duration_seconds_count[5m])

# p95 latency
histogram_quantile(0.95, rate(http_server_request_duration_seconds_bucket[5m]))

# Error rate
sum(rate(http_server_request_duration_seconds_count{http_response_status_code=~"5.."}[5m]))
/
sum(rate(http_server_request_duration_seconds_count[5m]))

# Payment success rate
sum(increase(payment_transactions_total{status="success"}[1h]))
/
sum(increase(payment_transactions_total[1h]))
```

## Alerts

### Alert Severity Levels

- **Critical**: Immediate action required, service/business impact
- **Warning**: Attention needed, potential future impact

### Alert Categories

- **infrastructure**: Service health and availability
- **performance**: Latency and throughput
- **security**: Authentication and suspicious activities
- **business**: Business metrics and SLO violations
- **slo**: Service Level Objective violations

### Key Alerts

#### Infrastructure
| Alert | Severity | Threshold | Description |
|-------|----------|-----------|-------------|
| ServiceDown | Critical | up == 0 for 1m | Service unreachable |
| HighErrorRate | Critical | >5% 5xx errors | High server error rate |
| HighResponseTime | Warning | p95 > 2s | Slow response time |
| SLOViolation | Critical | <99.9% availability | SLO breach |

#### Security
| Alert | Severity | Threshold | Description |
|-------|----------|-----------|-------------|
| HighFailedLoginRate | Warning | >10/s for 3m | Failed login spike |
| AccountLockoutSpike | Critical | >5 in 10m | Unusual lockout activity |
| SecurityEventDetected | Critical | >0 suspicious events | Security threat |
| SuspiciousPaymentAttempts | Warning | >5 in 5m | Payment fraud attempts |

#### Business
| Alert | Severity | Threshold | Description |
|-------|----------|-----------|-------------|
| PaymentGatewayDown | Critical | >10 timeouts/5m | Gateway unavailable |
| HighPaymentFailureRate | Critical | >5% failures | Payment issues |
| HighOrderCancellationRate | Warning | >10% cancelled | Order problems |
| SagaCompensationSpike | Warning | >10 in 10m | Saga failures |

#### RabbitMQ
| Alert | Severity | Threshold | Description |
|-------|----------|-----------|-------------|
| RabbitMQConnectionDown | Critical | Disconnected >1m | Lost connection |
| RabbitMQQueueBacklog | Warning | >1000 msgs >10m | Queue growing |
| DeadLetterQueueGrowing | Critical | >50 msgs/10m | Processing failures |
| NoActiveConsumers | Critical | 0 consumers >5m | Consumer down |

### Alert Response

When an alert fires:

1. **Check Grafana dashboards** for context
2. **Review logs** in relevant service
3. **Follow runbook** (link in alert annotation)
4. **Escalate** if unable to resolve within SLA

### Silence Alerts

For planned maintenance:
```bash
# Silence via AlertManager UI
http://localhost:9093/#/silences

# Or via API
curl -X POST http://localhost:9093/api/v1/silences \
  -H 'Content-Type: application/json' \
  -d '{
    "matchers": [{"name": "alertname", "value": "ServiceDown", "isRegex": false}],
    "startsAt": "2025-01-01T00:00:00Z",
    "endsAt": "2025-01-01T02:00:00Z",
    "comment": "Planned maintenance",
    "createdBy": "admin"
  }'
```

## Best Practices

### Metrics Implementation

1. **Use appropriate metric types**
   - Counter for cumulative values
   - Histogram for distributions
   - Gauge for current states

2. **Keep labels low-cardinality**
   - Max 10-20 unique values per label
   - Avoid user IDs, request IDs, timestamps

3. **Name metrics consistently**
   - Follow OpenTelemetry conventions
   - Include units in name (`_seconds`, `_total`, `_bytes`)

4. **Instrument critical paths**
   - Authentication flows
   - Payment processing
   - Order creation
   - Message processing

### Dashboard Design

1. **Use consistent time ranges**
   - Short-term: Last 15m-1h
   - Medium-term: Last 6-24h
   - Long-term: Last 7-30d

2. **Group related metrics**
   - Use dashboard rows for organization
   - Related panels side-by-side

3. **Add threshold lines**
   - SLO targets
   - Warning/critical levels

4. **Include context**
   - Panel descriptions
   - Links to runbooks
   - Relevant documentation

### Alert Configuration

1. **Set appropriate thresholds**
   - Based on historical data
   - Account for normal variations
   - Review and adjust quarterly

2. **Tune alert timing**
   - `for: 5m` for transient issues
   - `for: 1m` for critical outages

3. **Avoid alert fatigue**
   - Don't alert on every anomaly
   - Combine related alerts
   - Use warning vs critical wisely

4. **Write clear annotations**
   - Include affected service
   - Show metric value
   - Link to runbook

## Troubleshooting

### Common Issues

#### Metrics Not Appearing

1. Check service is emitting metrics:
   ```bash
   curl http://localhost:8080/metrics
   ```

2. Verify Prometheus is scraping:
   ```bash
   # Check targets in Prometheus UI
   http://localhost:9090/targets
   ```

3. Check OpenTelemetry Collector logs:
   ```bash
   docker logs otelcollector
   ```

#### High Cardinality Warnings

If Prometheus logs show cardinality warnings:

1. Review metrics for high-cardinality labels
2. Remove or aggregate problematic labels
3. Use recording rules for aggregation

#### Dashboard Not Loading

1. Check Grafana datasource configuration
2. Verify Prometheus is reachable
3. Check browser console for errors

#### Alerts Not Firing

1. Test alert expression in Prometheus:
   ```promql
   # Copy expression from alert_rules.yml
   sum(rate(payment_transactions_total{status="failed"}[10m])) / sum(rate(payment_transactions_total[10m])) > 0.05
   ```

2. Check AlertManager configuration
3. Verify alert routing rules

### Performance Tuning

#### Reduce Query Load

1. Use recording rules for expensive queries:
   ```yaml
   groups:
     - name: recording_rules
       interval: 30s
       rules:
         - record: job:http_requests:rate5m
           expr: sum(rate(http_server_request_duration_seconds_count[5m])) by (job)
   ```

2. Increase scrape intervals for non-critical metrics
3. Use `min_step` in Grafana queries

#### Reduce Storage

1. Adjust retention period in Prometheus:
   ```yaml
   storage:
     tsdb:
       retention.time: 15d
       retention.size: 10GB
   ```

2. Drop unused metrics
3. Use federation for long-term storage

### Getting Help

- **Documentation**: This guide and OpenTelemetry docs
- **Logs**: Check service and infrastructure logs
- **Community**: Internal Slack #observability channel

## Appendix

### Metric Reference

Complete list of all metrics: See domain-specific metric classes in `src/BuildingBlocks/Common.Logging/Metrics/`

### PromQL Examples

```promql
# Top 10 slowest endpoints
topk(10, histogram_quantile(0.95,
  sum(rate(http_server_request_duration_seconds_bucket[5m])) by (http_route, le)
))

# Success rate by service
sum by (job) (rate(http_server_request_duration_seconds_count{http_response_status_code!~"5.."}[5m]))
/
sum by (job) (rate(http_server_request_duration_seconds_count[5m]))

# Payment methods distribution
sum by (payment_method) (increase(payment_transactions_total[1h]))

# Queue processing lag
rabbitmq_queue_depth - rabbitmq_consumers_count * 100
```

### Resources

- [OpenTelemetry Semantic Conventions](https://opentelemetry.io/docs/specs/semconv/)
- [Prometheus Best Practices](https://prometheus.io/docs/practices/)
- [Grafana Dashboard Best Practices](https://grafana.com/docs/grafana/latest/dashboards/build-dashboards/best-practices/)
- [Google SRE Books](https://sre.google/books/)

---

**Last Updated**: 2025-10-31
**Maintainer**: DevOps Team
**Version**: 1.0.0
