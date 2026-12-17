
#nullable enable

namespace Hedra
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class AIModel
    {
        /// <summary>
        /// Environment-specific UUID of the model, or null for a code-backed model with no `ai_models` row (identified by `slug`). Being removed in favor of `slug` (model-registry plan step 7); prefer `slug`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Stable cross-environment identifier for the model, e.g. ``google/nano-banana``. Unique and identical across local/staging/production. Prefer ``slug`` over ``id`` when referencing models — ``id`` is environment-specific and will be removed in a later migration (model-registry plan step 7).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("slug")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Slug { get; set; }

        /// <summary>
        /// Name of the model
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Description of the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Type of generation the model applies to.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Type { get; set; }

        /// <summary>
        /// Aspect ratios the model supports.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspect_ratios")]
        public global::System.Collections.Generic.IList<string>? AspectRatios { get; set; }

        /// <summary>
        /// If set to (min, max), the model accepts any keyframe whose width/height ratio is in [min, max], not just the values in ``aspect_ratios``. The model snaps the output to its internal grid. ``aspect_ratios`` then serves as UI/preset labels rather than as an enum gate.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("aspect_ratio_range")]
        public global::System.Collections.Generic.IList<double>? AspectRatioRange { get; set; }

        /// <summary>
        /// Resolutions the model supports.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("resolutions")]
        public global::System.Collections.Generic.IList<string>? Resolutions { get; set; }

        /// <summary>
        /// Zero-based order in the Agent and onboarding shortlist for this modality. Null outside the shortlist and in API-key catalogs.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("onboarding_rank")]
        public int? OnboardingRank { get; set; }

        /// <summary>
        /// Backend-declared default output resolution for this model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default_resolution")]
        public string? DefaultResolution { get; set; }

        /// <summary>
        /// Durations the model supports.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("durations")]
        public global::System.Collections.Generic.IList<string>? Durations { get; set; }

        /// <summary>
        /// Output frame rates a video-upscale model can interpolate up to. Absent when the model offers no frame-rate control.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("target_frame_rates")]
        public global::System.Collections.Generic.IList<int>? TargetFrameRates { get; set; }

        /// <summary>
        /// Interpolation engines offered with `target_fps`, in display order; the first is the default. `price_multiplier` scales the whole upscale charge.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("fps_engines")]
        public global::System.Collections.Generic.IList<global::Hedra.FpsEngineOption>? FpsEngines { get; set; }

        /// <summary>
        /// True on a motion-control model: a `video` request naming it runs as motion control (a `motion_control` request is also accepted) and takes an optional `generated_video_inputs.character_orientation`. No slot in `inputs` states this, because orientation is a choice that carries no media. Null on models that are neither video nor video-to-video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("requires_character_orientation")]
        public bool? RequiresCharacterOrientation { get; set; }

        /// <summary>
        /// Whether a video model exposes a `generate_audio` toggle (audio on/off) when not driven by an input audio track. True when callers may pass `generate_audio=false` to suppress native audio; false when the model's audio behavior is fixed; null on models that are neither video nor video-to-video.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supports_generate_audio")]
        public bool? SupportsGenerateAudio { get; set; }

        /// <summary>
        /// Average generation duration in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("eta_ms")]
        public int? EtaMs { get; set; }

        /// <summary>
        /// Tags for model categorization.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        /// Maximum output duration in milliseconds for video/audio models.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_duration_ms")]
        public int? MaxDurationMs { get; set; }

        /// <summary>
        /// Whether the model supports custom resolution.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("custom_resolution")]
        public bool? CustomResolution { get; set; }

        /// <summary>
        /// Pricing details of the model.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("price_details")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Hedra.AIModelPrice PriceDetails { get; set; }

        /// <summary>
        /// Extensible pricing information with dimension modifiers for resolution, audio, etc.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("pricing")]
        public global::Hedra.Pricing? Pricing { get; set; }

        /// <summary>
        /// Min and max credits one generation can cost across the model's resolution/duration grid, computed server-side through the model's own pricing (sentinel durations billed as charged, audio-off discounts included). Null for models priced from a resolved asset (audio-driven, extension) — render the base price_details cost instead.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("credit_range")]
        public global::System.Collections.Generic.IList<int>? CreditRange { get; set; }

        /// <summary>
        /// Width and height for each aspect_ratio and resolution tuple.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dimensions")]
        public global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Hedra.Dimension>>? Dimensions { get; set; }

        /// <summary>
        /// Minimum character count for text prompts. Null means no minimum.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("min_prompt_length")]
        public int? MinPromptLength { get; set; }

        /// <summary>
        /// Maximum character count for text prompts. Null means no maximum.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_prompt_length")]
        public int? MaxPromptLength { get; set; }

        /// <summary>
        /// Whether the model accepts automatic server-side prompt enhancement during generation.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("supports_prompt_enhancement")]
        public bool? SupportsPromptEnhancement { get; set; }

        /// <summary>
        /// Whether enhancement is unavailable, uses the generic contract, or uses a reviewed model-specific guide.<br/>
        /// Default Value: generic
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("prompt_enhancement_mode")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Hedra.JsonConverters.AIModelPromptEnhancementModeJsonConverter))]
        public global::Hedra.AIModelPromptEnhancementMode? PromptEnhancementMode { get; set; }

        /// <summary>
        /// List of input modes the model supports. Each mode groups mutually exclusive input slots. The frontend picks one mode. text_to_video (no inputs) is always implicitly available for VIDEO type models. Null means the model takes no media input.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("inputs")]
        public global::System.Collections.Generic.IList<global::Hedra.InputMode>? Inputs { get; set; }

        /// <summary>
        /// Machine-readable conditional input rules the backend enforces at submit. Each rule's `when` is conjunctive over the closed keys `resolution` (matched against the effective resolution: the requested one, or `default_resolution` when omitted), `references_present` and `end_frame_present`; its `then` narrows what the model advertises — `audio_input_max_duration_ms` caps the driving audio, `durations` (int ms) replaces the offered durations, and `disallowed_resolutions` removes resolutions. When several rules match: numeric caps take the minimum, `durations` intersect, `disallowed_resolutions` union. Null when the model declares none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("conditional_constraints")]
        public global::System.Collections.Generic.IList<global::Hedra.ConditionalConstraint>? ConditionalConstraints { get; set; }

        /// <summary>
        /// Scalar options the model accepts per generation (closed enums and booleans), price-neutral unless a value declares a `price_multiplier` — the quote endpoint reflects any declared multiplier, so clients never do pricing math. Submit validates the request's `options` payload against this declaration; every default equals the provider's own default, so omission and explicit-default are equivalent. Null when the model publishes none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::System.Collections.Generic.IList<global::Hedra.ModelOption>? Options { get; set; }

        /// <summary>
        /// Ordered `slug`s of models to suggest when the user switches away after a failed generation (moderation/capacity rejection). Slug is the stable catalog identity to match on; the legacy `id` is nullable and absent on newer models, so it cannot address them. Only models present, not disabled and past their embargo in this build are listed. Null when the model declares no alternatives.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("alternative_model_slugs")]
        public global::System.Collections.Generic.IList<string>? AlternativeModelSlugs { get; set; }

        /// <summary>
        /// `slug`s of models that this model replaces in the web app, which omits them from this catalog. A client with a saved selection of one should select this model. Null when the model replaces none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("web_superseded_slugs")]
        public global::System.Collections.Generic.IList<string>? WebSupersededSlugs { get; set; }

        /// <summary>
        /// URL of the model's logo in SVG format.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("logo_url")]
        public string? LogoUrl { get; set; }

        /// <summary>
        /// Whether this is a premium model.<br/>
        /// Default Value: true
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("premium")]
        public bool? Premium { get; set; }

        /// <summary>
        /// Display order for UI sorting. Lower values appear first.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_order")]
        public int? DisplayOrder { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AIModel" /> class.
        /// </summary>
        /// <param name="slug">
        /// Stable cross-environment identifier for the model, e.g. ``google/nano-banana``. Unique and identical across local/staging/production. Prefer ``slug`` over ``id`` when referencing models — ``id`` is environment-specific and will be removed in a later migration (model-registry plan step 7).
        /// </param>
        /// <param name="name">
        /// Name of the model
        /// </param>
        /// <param name="type">
        /// Type of generation the model applies to.
        /// </param>
        /// <param name="priceDetails">
        /// Pricing details of the model.
        /// </param>
        /// <param name="id">
        /// Environment-specific UUID of the model, or null for a code-backed model with no `ai_models` row (identified by `slug`). Being removed in favor of `slug` (model-registry plan step 7); prefer `slug`.
        /// </param>
        /// <param name="description">
        /// Description of the model.
        /// </param>
        /// <param name="aspectRatios">
        /// Aspect ratios the model supports.
        /// </param>
        /// <param name="aspectRatioRange">
        /// If set to (min, max), the model accepts any keyframe whose width/height ratio is in [min, max], not just the values in ``aspect_ratios``. The model snaps the output to its internal grid. ``aspect_ratios`` then serves as UI/preset labels rather than as an enum gate.
        /// </param>
        /// <param name="resolutions">
        /// Resolutions the model supports.
        /// </param>
        /// <param name="onboardingRank">
        /// Zero-based order in the Agent and onboarding shortlist for this modality. Null outside the shortlist and in API-key catalogs.
        /// </param>
        /// <param name="defaultResolution">
        /// Backend-declared default output resolution for this model.
        /// </param>
        /// <param name="durations">
        /// Durations the model supports.
        /// </param>
        /// <param name="targetFrameRates">
        /// Output frame rates a video-upscale model can interpolate up to. Absent when the model offers no frame-rate control.
        /// </param>
        /// <param name="fpsEngines">
        /// Interpolation engines offered with `target_fps`, in display order; the first is the default. `price_multiplier` scales the whole upscale charge.
        /// </param>
        /// <param name="requiresCharacterOrientation">
        /// True on a motion-control model: a `video` request naming it runs as motion control (a `motion_control` request is also accepted) and takes an optional `generated_video_inputs.character_orientation`. No slot in `inputs` states this, because orientation is a choice that carries no media. Null on models that are neither video nor video-to-video.
        /// </param>
        /// <param name="supportsGenerateAudio">
        /// Whether a video model exposes a `generate_audio` toggle (audio on/off) when not driven by an input audio track. True when callers may pass `generate_audio=false` to suppress native audio; false when the model's audio behavior is fixed; null on models that are neither video nor video-to-video.
        /// </param>
        /// <param name="etaMs">
        /// Average generation duration in milliseconds.
        /// </param>
        /// <param name="tags">
        /// Tags for model categorization.
        /// </param>
        /// <param name="maxDurationMs">
        /// Maximum output duration in milliseconds for video/audio models.
        /// </param>
        /// <param name="customResolution">
        /// Whether the model supports custom resolution.
        /// </param>
        /// <param name="pricing">
        /// Extensible pricing information with dimension modifiers for resolution, audio, etc.
        /// </param>
        /// <param name="creditRange">
        /// Min and max credits one generation can cost across the model's resolution/duration grid, computed server-side through the model's own pricing (sentinel durations billed as charged, audio-off discounts included). Null for models priced from a resolved asset (audio-driven, extension) — render the base price_details cost instead.
        /// </param>
        /// <param name="dimensions">
        /// Width and height for each aspect_ratio and resolution tuple.
        /// </param>
        /// <param name="minPromptLength">
        /// Minimum character count for text prompts. Null means no minimum.
        /// </param>
        /// <param name="maxPromptLength">
        /// Maximum character count for text prompts. Null means no maximum.
        /// </param>
        /// <param name="supportsPromptEnhancement">
        /// Whether the model accepts automatic server-side prompt enhancement during generation.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="promptEnhancementMode">
        /// Whether enhancement is unavailable, uses the generic contract, or uses a reviewed model-specific guide.<br/>
        /// Default Value: generic
        /// </param>
        /// <param name="inputs">
        /// List of input modes the model supports. Each mode groups mutually exclusive input slots. The frontend picks one mode. text_to_video (no inputs) is always implicitly available for VIDEO type models. Null means the model takes no media input.
        /// </param>
        /// <param name="conditionalConstraints">
        /// Machine-readable conditional input rules the backend enforces at submit. Each rule's `when` is conjunctive over the closed keys `resolution` (matched against the effective resolution: the requested one, or `default_resolution` when omitted), `references_present` and `end_frame_present`; its `then` narrows what the model advertises — `audio_input_max_duration_ms` caps the driving audio, `durations` (int ms) replaces the offered durations, and `disallowed_resolutions` removes resolutions. When several rules match: numeric caps take the minimum, `durations` intersect, `disallowed_resolutions` union. Null when the model declares none.
        /// </param>
        /// <param name="options">
        /// Scalar options the model accepts per generation (closed enums and booleans), price-neutral unless a value declares a `price_multiplier` — the quote endpoint reflects any declared multiplier, so clients never do pricing math. Submit validates the request's `options` payload against this declaration; every default equals the provider's own default, so omission and explicit-default are equivalent. Null when the model publishes none.
        /// </param>
        /// <param name="alternativeModelSlugs">
        /// Ordered `slug`s of models to suggest when the user switches away after a failed generation (moderation/capacity rejection). Slug is the stable catalog identity to match on; the legacy `id` is nullable and absent on newer models, so it cannot address them. Only models present, not disabled and past their embargo in this build are listed. Null when the model declares no alternatives.
        /// </param>
        /// <param name="webSupersededSlugs">
        /// `slug`s of models that this model replaces in the web app, which omits them from this catalog. A client with a saved selection of one should select this model. Null when the model replaces none.
        /// </param>
        /// <param name="logoUrl">
        /// URL of the model's logo in SVG format.
        /// </param>
        /// <param name="premium">
        /// Whether this is a premium model.<br/>
        /// Default Value: true
        /// </param>
        /// <param name="displayOrder">
        /// Display order for UI sorting. Lower values appear first.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AIModel(
            string slug,
            string name,
            string type,
            global::Hedra.AIModelPrice priceDetails,
            string? id,
            string? description,
            global::System.Collections.Generic.IList<string>? aspectRatios,
            global::System.Collections.Generic.IList<double>? aspectRatioRange,
            global::System.Collections.Generic.IList<string>? resolutions,
            int? onboardingRank,
            string? defaultResolution,
            global::System.Collections.Generic.IList<string>? durations,
            global::System.Collections.Generic.IList<int>? targetFrameRates,
            global::System.Collections.Generic.IList<global::Hedra.FpsEngineOption>? fpsEngines,
            bool? requiresCharacterOrientation,
            bool? supportsGenerateAudio,
            int? etaMs,
            global::System.Collections.Generic.IList<string>? tags,
            int? maxDurationMs,
            bool? customResolution,
            global::Hedra.Pricing? pricing,
            global::System.Collections.Generic.IList<int>? creditRange,
            global::System.Collections.Generic.Dictionary<string, global::System.Collections.Generic.Dictionary<string, global::Hedra.Dimension>>? dimensions,
            int? minPromptLength,
            int? maxPromptLength,
            bool? supportsPromptEnhancement,
            global::Hedra.AIModelPromptEnhancementMode? promptEnhancementMode,
            global::System.Collections.Generic.IList<global::Hedra.InputMode>? inputs,
            global::System.Collections.Generic.IList<global::Hedra.ConditionalConstraint>? conditionalConstraints,
            global::System.Collections.Generic.IList<global::Hedra.ModelOption>? options,
            global::System.Collections.Generic.IList<string>? alternativeModelSlugs,
            global::System.Collections.Generic.IList<string>? webSupersededSlugs,
            string? logoUrl,
            bool? premium,
            int? displayOrder)
        {
            this.Id = id;
            this.Slug = slug ?? throw new global::System.ArgumentNullException(nameof(slug));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Description = description;
            this.Type = type ?? throw new global::System.ArgumentNullException(nameof(type));
            this.AspectRatios = aspectRatios;
            this.AspectRatioRange = aspectRatioRange;
            this.Resolutions = resolutions;
            this.OnboardingRank = onboardingRank;
            this.DefaultResolution = defaultResolution;
            this.Durations = durations;
            this.TargetFrameRates = targetFrameRates;
            this.FpsEngines = fpsEngines;
            this.RequiresCharacterOrientation = requiresCharacterOrientation;
            this.SupportsGenerateAudio = supportsGenerateAudio;
            this.EtaMs = etaMs;
            this.Tags = tags;
            this.MaxDurationMs = maxDurationMs;
            this.CustomResolution = customResolution;
            this.PriceDetails = priceDetails ?? throw new global::System.ArgumentNullException(nameof(priceDetails));
            this.Pricing = pricing;
            this.CreditRange = creditRange;
            this.Dimensions = dimensions;
            this.MinPromptLength = minPromptLength;
            this.MaxPromptLength = maxPromptLength;
            this.SupportsPromptEnhancement = supportsPromptEnhancement;
            this.PromptEnhancementMode = promptEnhancementMode;
            this.Inputs = inputs;
            this.ConditionalConstraints = conditionalConstraints;
            this.Options = options;
            this.AlternativeModelSlugs = alternativeModelSlugs;
            this.WebSupersededSlugs = webSupersededSlugs;
            this.LogoUrl = logoUrl;
            this.Premium = premium;
            this.DisplayOrder = displayOrder;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AIModel" /> class.
        /// </summary>
        public AIModel()
        {
        }

    }
}