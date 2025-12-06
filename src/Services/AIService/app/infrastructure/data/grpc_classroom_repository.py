

import logging
from pathlib import Path
from typing import Dict, Any, Optional
from datetime import datetime, timedelta

import grpc  # type: ignore
from google.protobuf import wrappers_pb2  # type: ignore

from app.core.data.classroom_repository import ClassroomRepository
from app.infrastructure.data.fixtures.mock_classroom_data import get_mock_classroom_data

# Note: These imports will need to be generated from proto files
# For now, we'll use a placeholder approach
# from app.grpc.generated.Classroom import classrooms_pb2
# from app.grpc.generated.Classroom import classrooms_pb2_grpc

logger = logging.getLogger(__name__)


class GrpcClassroomRepository(ClassroomRepository):

    def __init__(
        self,
        endpoint: str,
        fallback: Optional[Dict[str, Any]] = None,
        use_tls: bool = False,
        cert_path: Optional[str] = None,
        authority_override: Optional[str] = None,
    ):
        sanitized_endpoint = endpoint.strip()
        if sanitized_endpoint.startswith(("http://", "https://")):
            sanitized_endpoint = sanitized_endpoint.split("://", 1)[1]
            logger.warning(
                "Removed protocol prefix from gRPC endpoint",
                extra={"original": endpoint, "sanitized": sanitized_endpoint}
            )
        if ":" not in sanitized_endpoint:
            logger.warning(
                "gRPC endpoint missing port number. gRPC may use default port.",
                extra={"endpoint": sanitized_endpoint}
            )
        
        self.endpoint = sanitized_endpoint
        self.fallback_data = fallback
        self.use_tls = use_tls
        self.cert_path = cert_path
        self.authority_override = authority_override
        self._channel: Optional[grpc.aio.Channel] = None
        self._classroom_stub = None  # Will be set when proto files are available
        self._last_call_used_fallback: bool = False

    def was_fallback_used(self) -> bool:
        """Check if the last call used fallback data."""
        return self._last_call_used_fallback

    async def get_classroom_data(
        self,
        classroom_id: Optional[int] = None,
        student_id: Optional[str] = None,
        analysis_period_days: Optional[int] = None
    ) -> Dict[str, Any]:
        """Retrieve complete classroom data from gRPC service."""
        # Reset fallback flag at the start of each call
        self._last_call_used_fallback = False

        if not classroom_id:
            logger.warning("Classroom ID missing. Falling back to mock data.")
            self._last_call_used_fallback = True
            data = get_mock_classroom_data()
            if analysis_period_days:
                self._adjust_analysis_period(data, analysis_period_days)
            return data

        logger.debug(
            "Requesting classroom data via gRPC",
            extra={"classroom_id": classroom_id, "endpoint": self.endpoint},
        )

        try:
            # TODO: Implement actual gRPC calls when proto files are available
            # For now, this is a placeholder that will use fallback
            # Once proto files are generated, uncomment and implement:
            #
            # await self._ensure_channel()
            # classroom = await self._fetch_classroom(classroom_id)
            # statistics = await self._fetch_classroom_statistics(classroom_id)
            # data = self._map_to_classroom_data(classroom, statistics, student_id, analysis_period_days)
            #
            
            logger.warning(
                "gRPC proto files not yet available. Using fallback data.",
                extra={"classroom_id": classroom_id}
            )
            
            # Always use fallback when proto not available
            logger.warning("Falling back to mock data due to missing proto implementation.")
            self._last_call_used_fallback = True
            data = get_mock_classroom_data()
            if analysis_period_days:
                self._adjust_analysis_period(data, analysis_period_days)
            return data
            
            raise NotImplementedError(
                "gRPC classroom repository requires proto files to be generated. "
                "Please generate Python code from classroom.proto files."
            )
            
        except grpc.aio.AioRpcError as error:
            error_details = {
                "classroom_id": classroom_id,
                "endpoint": self.endpoint,
                "status_code": error.code().name if hasattr(error.code(), 'name') else str(error.code()),
                "status_value": error.code().value[0] if hasattr(error.code(), 'value') else None,
                "details": error.details(),
                "use_tls": self.use_tls,
            }
            logger.exception(
                "gRPC error fetching classroom data",
                extra=error_details,
            )
            
            if error.code() == grpc.StatusCode.UNAVAILABLE:
                logger.error(
                    f"gRPC service unavailable. Endpoint: {self.endpoint}. "
                    f"This may indicate: 1) Service is not running, 2) Network connectivity issue, "
                    f"3) Port not accessible, 4) DNS resolution failure.",
                    extra=error_details
                )
            
            # Always use fallback on gRPC error
            logger.warning("Falling back to mock data due to gRPC error.")
            self._last_call_used_fallback = True
            data = get_mock_classroom_data()
            if analysis_period_days:
                self._adjust_analysis_period(data, analysis_period_days)
            return data
            raise

    def _adjust_analysis_period(self, data: Dict[str, Any], days: int) -> None:
        """Adjust analysis period in data if specified."""
        to_date = datetime.utcnow()
        from_date = to_date - timedelta(days=days)
        
        data["analysis_period"] = {
            "from_date": from_date.isoformat() + "Z",
            "to_date": to_date.isoformat() + "Z",
            "days_back": days,
        }

    # TODO: Implement these methods when proto files are available
    # async def _fetch_classroom(self, classroom_id: int):
    #     """Fetch classroom details via gRPC."""
    #     stub = await self._get_classroom_stub()
    #     request = classrooms_pb2.GetClassroomRequest(id=classroom_id)
    #     return await stub.GetClassroomById(request)
    #
    # async def _fetch_classroom_statistics(self, classroom_id: int):
    #     """Fetch classroom statistics via gRPC."""
    #     stub = await self._get_classroom_stub()
    #     request = classrooms_pb2.GetClassroomRequest(id=classroom_id)
    #     return await stub.GetClassroomStatistic(request)
    #
    # def _map_to_classroom_data(
    #     self,
    #     classroom_proto,
    #     statistics_proto,
    #     student_id: Optional[str],
    #     analysis_period_days: Optional[int]
    # ) -> Dict[str, Any]:
    #     """Map gRPC proto responses to classroom data dictionary format."""
    #     # Implementation to map proto to expected format
    #     pass

    async def _get_classroom_stub(self):
        """Get classroom service stub."""
        await self._ensure_channel()
        # return self._classroom_stub
        raise NotImplementedError("Proto files not yet available")

    async def _ensure_channel(self) -> None:
        """Ensure gRPC channel is established."""
        if self._channel is None:
            if self.use_tls:
                credentials = self._get_ssl_credentials()
                options = []
                if self.authority_override:
                    options.append(
                        ("grpc.ssl_target_name_override", self.authority_override)
                    )
                self._channel = grpc.aio.secure_channel(
                    self.endpoint,
                    credentials,
                    options=options or None,
                )
                logger.info(
                    "Established secure gRPC channel",
                    extra={"endpoint": self.endpoint, "override": self.authority_override},
                )
            else:
                self._channel = grpc.aio.insecure_channel(self.endpoint)
                logger.info(
                    "Established insecure gRPC channel",
                    extra={"endpoint": self.endpoint},
                )

            # TODO: Initialize stub when proto files are available
            # self._classroom_stub = classrooms_pb2_grpc.GrpcClassroomStub(self._channel)

    def _get_ssl_credentials(self) -> grpc.ChannelCredentials:
        """Get SSL credentials for secure channel."""
        if not hasattr(self, '_ssl_credentials') or self._ssl_credentials is None:
            root_certs = self._load_root_certificates()
            self._ssl_credentials = grpc.ssl_channel_credentials(root_certificates=root_certs)
        return self._ssl_credentials

    def _load_root_certificates(self) -> Optional[bytes]:
        """Load root certificates from file."""
        if not self.cert_path:
            logger.debug("No custom gRPC certificate path provided; using system trust store.")
            return None

        cert_file = Path(self.cert_path)
        if not cert_file.exists():
            logger.warning(
                "Provided gRPC certificate path does not exist. Falling back to system trust store.",
                extra={"cert_path": self.cert_path},
            )
            return None

        try:
            data = cert_file.read_bytes()
            logger.info(
                "Loaded custom gRPC root certificate.",
                extra={"cert_path": self.cert_path},
            )
            return data
        except OSError as error:
            logger.warning(
                "Failed to read gRPC certificate file. Falling back to system trust store.",
                extra={"cert_path": self.cert_path, "error": str(error)},
            )
            return None




