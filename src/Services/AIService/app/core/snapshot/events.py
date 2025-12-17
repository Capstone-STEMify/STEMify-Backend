from __future__ import annotations

from dataclasses import dataclass
from typing import Any, Dict, Optional

import logging

from app.core.snapshot.classroom_snapshot_store import (
    ClassroomSnapshotStore,
    ClassroomSnapshotUpdater,
)


logger = logging.getLogger(__name__)


@dataclass
class ClassroomEvent:
    """
    Lightweight representation of a classroom-related event that may
    impact the learning snapshot.

    This is intentionally generic so it can be wired to different
    event buses (Kafka, RabbitMQ, gRPC streams, etc.) later.
    """

    type: str
    classroom_id: int
    student_id: Optional[str] = None
    payload: Optional[Dict[str, Any]] = None


class ClassroomSnapshotEventHandler:
    """
    Event-driven handler that keeps ClassroomSnapshotStore up to date.

    Strategy (simple version):
    - For high-frequency events (e.g., assignment graded, quiz completed),
      prefer incremental updates via `update_with_delta` when possible.
    - Fallback to full snapshot refresh, but the per-classroom cooldown
      in ClassroomSnapshotStore ensures we don't overload gRPC.
    """

    def __init__(
        self,
        snapshot_store: ClassroomSnapshotStore,
        snapshot_updater: ClassroomSnapshotUpdater,
    ) -> None:
        self._snapshot_store = snapshot_store
        self._snapshot_updater = snapshot_updater

    async def handle_event(self, event: ClassroomEvent) -> None:
        """
        Main entrypoint for classroom events.

        For now we use a simple heuristic:
        - Try to apply a small delta if event.payload is provided.
        - If there is no existing snapshot for this classroom, or
          if the delta cannot be applied, rely on full refresh using
          ClassroomSnapshotUpdater (which is already cooldown-aware).
        """
        classroom_id = event.classroom_id

        # First try delta-based update if a snapshot already exists
        if event.payload:
            snapshot = self._snapshot_store.update_with_delta(
                classroom_id=classroom_id,
                delta=event.payload,
            )
            if snapshot:
                logger.debug(
                    "[ClassroomSnapshotEventHandler] Applied delta update from event",
                    extra={"classroom_id": classroom_id, "event_type": event.type},
                )
                return

        # If there is no snapshot yet or delta failed, trigger a refresh.
        # The underlying updater will respect cooldown and avoid spamming gRPC.
        logger.info(
            "[ClassroomSnapshotEventHandler] Falling back to snapshot refresh from event",
            extra={"classroom_id": classroom_id, "event_type": event.type},
        )
        await self._snapshot_updater.get_or_refresh_snapshot(
            classroom_id=classroom_id,
            student_id=event.student_id,
        )


