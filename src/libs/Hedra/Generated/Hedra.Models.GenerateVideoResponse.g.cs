
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Hedra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GenerateVideoResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("workspace_id")]
        public string? WorkspaceId { get; set; }

        /// <summary>
        /// Optional agent thread ID to associate this generation with.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("agent_thread_id")]
        public global::System.Guid? AgentThreadId { get; set; }

        /// <summary>
        /// Optional pre-reserved generation ID. If provided, this ID will be used instead of generating a new one. For batch operations (batch_size &gt; 1), use generation_ids instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_id")]
        public global::System.Guid? GenerationId { get; set; }

        /// <summary>
        /// Optional list of pre-reserved generation IDs for batch operations. Length must match batch_size. Mutually exclusive with generation_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generation_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? GenerationIds { get; set; }

        /// <summary>
        /// Optional pre-reserved asset ID. Used as the produced media+asset resource_id so the client knows the asset's identity at request time. For batch operations (batch_size &gt; 1), use reserved_asset_ids instead. Named distinctly from the response's `asset_id` (the produced asset) so the two don't collide across the request/response inheritance chain — mirrors generation_id (request) vs id (response).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reserved_asset_id")]
        public global::System.Guid? ReservedAssetId { get; set; }

        /// <summary>
        /// Optional list of pre-reserved asset IDs for batch operations. Length must match batch_size, parallel to generation_ids. Mutually exclusive with reserved_asset_id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reserved_asset_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? ReservedAssetIds { get; set; }

        /// <summary>
        /// Default Value: video
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string? Type { get; set; }

        /// <summary>
        /// Optional human-friendly name for the generated asset.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// Deprecated. Use `model_slug` to select the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ai_model_id")]
        [global::System.Obsolete("This property marked as deprecated.")]
        public global::System.Guid? AiModelId { get; set; }

        /// <summary>
        /// The slug of the model to use. Alternative to the deprecated model id.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model_slug")]
        public string? ModelSlug { get; set; }

        /// <summary>
        /// The id of the Image asset to use as the start keyframe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_keyframe_id")]
        public global::System.Guid? StartKeyframeId { get; set; }

        /// <summary>
        /// The URL of the image to use as the start keyframe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("start_keyframe_url")]
        public string? StartKeyframeUrl { get; set; }

        /// <summary>
        /// The id of the Image asset to use as the end keyframe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_keyframe_id")]
        public global::System.Guid? EndKeyframeId { get; set; }

        /// <summary>
        /// The URL of the image to use as the end keyframe.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("end_keyframe_url")]
        public string? EndKeyframeUrl { get; set; }

        /// <summary>
        /// The id of the Audio asset to use, or a list of ids for multi-speaker generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_id")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Hedra.JsonConverters.AnyOfJsonConverter<global::System.Guid?, global::System.Collections.Generic.IList<global::System.Guid>>))]
        public global::Hedra.AnyOf<global::System.Guid?, global::System.Collections.Generic.IList<global::System.Guid>>? AudioId { get; set; }

        /// <summary>
        /// Optional TTS parameters for server-side audio generation. If provided (and audio_id is not), audio will be generated from these params before video generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_generation")]
        public global::Hedra.GenerateTextToSpeechRequest? AudioGeneration { get; set; }

        /// <summary>
        /// Audio start offset in milliseconds. Negative values prepend silence (e.g., -1000 adds 1s silence before audio). Positive values crop from the beginning of the source audio (e.g., 2000 skips the first 2s). Use with generated_video_inputs.duration_ms to control total output length.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_start_ms")]
        public int? AudioStartMs { get; set; }

        /// <summary>
        /// The id(s) of the audio(s) to reference in the generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_audio_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? ReferenceAudioIds { get; set; }

        /// <summary>
        /// The id(s) of the image(s) to reference in the generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_image_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? ReferenceImageIds { get; set; }

        /// <summary>
        /// The id(s) of the video(s) to reference in the generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("reference_video_ids")]
        public global::System.Collections.Generic.IList<global::System.Guid>? ReferenceVideoIds { get; set; }

        /// <summary>
        /// The id of the Video asset to use as input. For motion control models this is the driving video; for Google Veo models this triggers video extension.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("video_id")]
        public global::System.Guid? VideoId { get; set; }

        /// <summary>
        /// Inputs for generating the video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("generated_video_inputs")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Hedra.GeneratedVideoInputs GeneratedVideoInputs { get; set; }

        /// <summary>
        /// Optional durable post-processing applied after generation. These settings do not change the selected model or publish an Upscale catalog entry.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("post_processing")]
        public global::Hedra.VideoPostProcessingSettings? PostProcessing { get; set; }

        /// <summary>
        /// Number of video variations to generate (1-8). When &gt; 1, batch_results will contain all generation results.<br/>
        /// Default Value: 1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("batch_size")]
        public int? BatchSize { get; set; }

        /// <summary>
        /// Unique identifier linking all generations in a batch.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("batch_generation_id")]
        public string? BatchGenerationId { get; set; }

        /// <summary>
        /// The id of the generation created.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid Id { get; set; }

        /// <summary>
        /// The id of the video asset resulting from the generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("asset_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Guid AssetId { get; set; }

        /// <summary>
        /// Date the generation was submitted.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string CreatedAt { get; set; }

        /// <summary>
        /// Status of the generation
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Hedra.JsonConverters.GenerationStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Hedra.GenerationStatus Status { get; set; }

        /// <summary>
        /// Current progress to completion. Between 0-1
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("progress")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Progress { get; set; }

        /// <summary>
        /// Seconds until the first completion estimate; 0 once it has passed. May be None if no historical data available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eta_sec")]
        public int? EtaSec { get; set; }

        /// <summary>
        /// All generation results in the batch. Always populated (even for batch_size=1). The main response fields (id, asset_id, etc.) reflect the first successful generation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("batch_results")]
        public global::System.Collections.Generic.IList<global::Hedra.BatchVideoResultItem>? BatchResults { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateVideoResponse" /> class.
        /// </summary>
        /// <param name="generatedVideoInputs">
        /// Inputs for generating the video.
        /// </param>
        /// <param name="id">
        /// The id of the generation created.
        /// </param>
        /// <param name="assetId">
        /// The id of the video asset resulting from the generation.
        /// </param>
        /// <param name="createdAt">
        /// Date the generation was submitted.
        /// </param>
        /// <param name="status">
        /// Status of the generation
        /// </param>
        /// <param name="progress">
        /// Current progress to completion. Between 0-1
        /// </param>
        /// <param name="workspaceId"></param>
        /// <param name="agentThreadId">
        /// Optional agent thread ID to associate this generation with.
        /// </param>
        /// <param name="generationId">
        /// Optional pre-reserved generation ID. If provided, this ID will be used instead of generating a new one. For batch operations (batch_size &gt; 1), use generation_ids instead.
        /// </param>
        /// <param name="generationIds">
        /// Optional list of pre-reserved generation IDs for batch operations. Length must match batch_size. Mutually exclusive with generation_id.
        /// </param>
        /// <param name="reservedAssetId">
        /// Optional pre-reserved asset ID. Used as the produced media+asset resource_id so the client knows the asset's identity at request time. For batch operations (batch_size &gt; 1), use reserved_asset_ids instead. Named distinctly from the response's `asset_id` (the produced asset) so the two don't collide across the request/response inheritance chain — mirrors generation_id (request) vs id (response).
        /// </param>
        /// <param name="reservedAssetIds">
        /// Optional list of pre-reserved asset IDs for batch operations. Length must match batch_size, parallel to generation_ids. Mutually exclusive with reserved_asset_id.
        /// </param>
        /// <param name="type">
        /// Default Value: video
        /// </param>
        /// <param name="name">
        /// Optional human-friendly name for the generated asset.
        /// </param>
        /// <param name="modelSlug">
        /// The slug of the model to use. Alternative to the deprecated model id.
        /// </param>
        /// <param name="startKeyframeId">
        /// The id of the Image asset to use as the start keyframe.
        /// </param>
        /// <param name="startKeyframeUrl">
        /// The URL of the image to use as the start keyframe.
        /// </param>
        /// <param name="endKeyframeId">
        /// The id of the Image asset to use as the end keyframe.
        /// </param>
        /// <param name="endKeyframeUrl">
        /// The URL of the image to use as the end keyframe.
        /// </param>
        /// <param name="audioId">
        /// The id of the Audio asset to use, or a list of ids for multi-speaker generation.
        /// </param>
        /// <param name="audioGeneration">
        /// Optional TTS parameters for server-side audio generation. If provided (and audio_id is not), audio will be generated from these params before video generation.
        /// </param>
        /// <param name="audioStartMs">
        /// Audio start offset in milliseconds. Negative values prepend silence (e.g., -1000 adds 1s silence before audio). Positive values crop from the beginning of the source audio (e.g., 2000 skips the first 2s). Use with generated_video_inputs.duration_ms to control total output length.
        /// </param>
        /// <param name="referenceAudioIds">
        /// The id(s) of the audio(s) to reference in the generation.
        /// </param>
        /// <param name="referenceImageIds">
        /// The id(s) of the image(s) to reference in the generation.
        /// </param>
        /// <param name="referenceVideoIds">
        /// The id(s) of the video(s) to reference in the generation.
        /// </param>
        /// <param name="videoId">
        /// The id of the Video asset to use as input. For motion control models this is the driving video; for Google Veo models this triggers video extension.
        /// </param>
        /// <param name="postProcessing">
        /// Optional durable post-processing applied after generation. These settings do not change the selected model or publish an Upscale catalog entry.
        /// </param>
        /// <param name="batchSize">
        /// Number of video variations to generate (1-8). When &gt; 1, batch_results will contain all generation results.<br/>
        /// Default Value: 1
        /// </param>
        /// <param name="batchGenerationId">
        /// Unique identifier linking all generations in a batch.
        /// </param>
        /// <param name="etaSec">
        /// Seconds until the first completion estimate; 0 once it has passed. May be None if no historical data available.
        /// </param>
        /// <param name="batchResults">
        /// All generation results in the batch. Always populated (even for batch_size=1). The main response fields (id, asset_id, etc.) reflect the first successful generation.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GenerateVideoResponse(
            global::Hedra.GeneratedVideoInputs generatedVideoInputs,
            global::System.Guid id,
            global::System.Guid assetId,
            string createdAt,
            global::Hedra.GenerationStatus status,
            double progress,
            string? workspaceId,
            global::System.Guid? agentThreadId,
            global::System.Guid? generationId,
            global::System.Collections.Generic.IList<global::System.Guid>? generationIds,
            global::System.Guid? reservedAssetId,
            global::System.Collections.Generic.IList<global::System.Guid>? reservedAssetIds,
            string? type,
            string? name,
            string? modelSlug,
            global::System.Guid? startKeyframeId,
            string? startKeyframeUrl,
            global::System.Guid? endKeyframeId,
            string? endKeyframeUrl,
            global::Hedra.AnyOf<global::System.Guid?, global::System.Collections.Generic.IList<global::System.Guid>>? audioId,
            global::Hedra.GenerateTextToSpeechRequest? audioGeneration,
            int? audioStartMs,
            global::System.Collections.Generic.IList<global::System.Guid>? referenceAudioIds,
            global::System.Collections.Generic.IList<global::System.Guid>? referenceImageIds,
            global::System.Collections.Generic.IList<global::System.Guid>? referenceVideoIds,
            global::System.Guid? videoId,
            global::Hedra.VideoPostProcessingSettings? postProcessing,
            int? batchSize,
            string? batchGenerationId,
            int? etaSec,
            global::System.Collections.Generic.IList<global::Hedra.BatchVideoResultItem>? batchResults)
        {
            this.WorkspaceId = workspaceId;
            this.AgentThreadId = agentThreadId;
            this.GenerationId = generationId;
            this.GenerationIds = generationIds;
            this.ReservedAssetId = reservedAssetId;
            this.ReservedAssetIds = reservedAssetIds;
            this.Type = type;
            this.Name = name;
            this.ModelSlug = modelSlug;
            this.StartKeyframeId = startKeyframeId;
            this.StartKeyframeUrl = startKeyframeUrl;
            this.EndKeyframeId = endKeyframeId;
            this.EndKeyframeUrl = endKeyframeUrl;
            this.AudioId = audioId;
            this.AudioGeneration = audioGeneration;
            this.AudioStartMs = audioStartMs;
            this.ReferenceAudioIds = referenceAudioIds;
            this.ReferenceImageIds = referenceImageIds;
            this.ReferenceVideoIds = referenceVideoIds;
            this.VideoId = videoId;
            this.GeneratedVideoInputs = generatedVideoInputs ?? throw new global::System.ArgumentNullException(nameof(generatedVideoInputs));
            this.PostProcessing = postProcessing;
            this.BatchSize = batchSize;
            this.BatchGenerationId = batchGenerationId;
            this.Id = id;
            this.AssetId = assetId;
            this.CreatedAt = createdAt ?? throw new global::System.ArgumentNullException(nameof(createdAt));
            this.Status = status;
            this.Progress = progress;
            this.EtaSec = etaSec;
            this.BatchResults = batchResults;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GenerateVideoResponse" /> class.
        /// </summary>
        public GenerateVideoResponse()
        {
        }

    }
}