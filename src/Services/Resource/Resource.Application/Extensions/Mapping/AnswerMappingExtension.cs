namespace Resource.Application.Extensions.Mapping
{
    public static class AnswerMappingExtension
    {
        // Map Domain AnswerResponse to gRPC AnswerResponse
        public static Shared.Protos.Resource.AnswerDTO ToGrpcAnswerDTO(
            this Resource.Application.Models.Answer.AnswerResponse model
        )
        {
            var grpcAnswer = new Shared.Protos.Resource.AnswerDTO
            {
                Id = model.Id,
                Content = model.Content ?? string.Empty,
                IsCorrect = model.IsCorrect,
                QuestionId = model.QuestionId,
            };

            return grpcAnswer;
        }

        public static Shared.Protos.Resource.AnswerDTO ToGrpcAnswerDTO(
            this Resource.Domain.Entities.Answer model
        )
        {
            var grpcAnswer = new Shared.Protos.Resource.AnswerDTO
            {
                Id = model.Id,
                Content = model.Content ?? string.Empty,
                IsCorrect = model.IsCorrect,
                QuestionId = model.QuestionId,
            };

            return grpcAnswer;
        }
    }
}
