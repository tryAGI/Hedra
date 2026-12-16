
#nullable enable

namespace Hedra
{
    /// <summary>
    /// Fine-grained generation reason codes, published as ``reason_code``.<br/>
    /// The second level under the coarse ``ErrorCode`` (AIP-193), mirroring<br/>
    /// ``AgentErrorCode`` on the agent side. ``ErrorCode`` drives HTTP status and<br/>
    /// is deliberately small; this says which of several situations sharing that<br/>
    /// code actually occurred, and it is what clients key user-facing copy off.<br/>
    /// ``ErrorCode`` also carries the default retryability, but it cannot always<br/>
    /// be right: one coarse code can cover both a deterministic refusal and a<br/>
    /// nondeterministic one. Where a provider draws that distinction and we can<br/>
    /// read it, the reason code is what refines it — see<br/>
    /// ``MODERATION_OUTPUT_TRANSIENT``.<br/>
    /// ``MODERATION_FAILED`` is the motivating case. It currently renders one<br/>
    /// sentence — "Try rephrasing your prompt" — for every moderation rejection,<br/>
    /// which is wrong advice when a provider refused a reference image or video<br/>
    /// for depicting a real person: the prompt is not the problem and rephrasing<br/>
    /// it cannot help. Providers name that case distinctly (BytePlus as the<br/>
    /// ``.PrivacyInformation`` sub-code, Google as a likeness message), so the<br/>
    /// distinction is theirs, not ours to infer.<br/>
    /// The per-member comments below name the ``reason_params`` keys a code uses<br/>
    /// when it carries values. Those names are fixed per code, but their<br/>
    /// *presence* is not: the same situation is often detectable at more than one<br/>
    /// point in the pipeline, and those points do not hold the same facts — a<br/>
    /// pre-dispatch check that decoded the image knows its dimensions, while the<br/>
    /// provider rejection of the same image knows only that it was refused. Both<br/>
    /// publish the code; only the first can publish the numbers. Emitting the<br/>
    /// code either way is deliberate, because the code is what a client keys copy<br/>
    /// off, and a client that gates on the values it needs degrades to coarser<br/>
    /// copy on its own. Never invent a value to fill a key.<br/>
    /// Append-only, and pinned by ``test/lint/test_error_codes_are_append_only``:<br/>
    /// clients switch on these string values.
    /// </summary>
    public enum GenerationReasonCode
    {
        /// <summary>
        ///
        /// </summary>
        AudioDurationTooShort,
        /// <summary>
        ///
        /// </summary>
        AudioNoSpeech,
        /// <summary>
        ///
        /// </summary>
        AudioReferenceRequiresVisual,
        /// <summary>
        ///
        /// </summary>
        AudioSpeakerCountUnsupported,
        /// <summary>
        ///
        /// </summary>
        ImageAspectRatioUnsupported,
        /// <summary>
        ///
        /// </summary>
        ImageFileSizeUnsupported,
        /// <summary>
        ///
        /// </summary>
        ImageResolutionUnsupported,
        /// <summary>
        ///
        /// </summary>
        ImageSubjectNotDetected,
        /// <summary>
        ///
        /// </summary>
        InputMediaRejected,
        /// <summary>
        ///
        /// </summary>
        ModerationCopyright,
        /// <summary>
        ///
        /// </summary>
        ModerationLikeness,
        /// <summary>
        ///
        /// </summary>
        ModerationMinors,
        /// <summary>
        ///
        /// </summary>
        ModerationOutputTransient,
        /// <summary>
        ///
        /// </summary>
        MusicPromptCopyrightPolicy,
        /// <summary>
        ///
        /// </summary>
        ReferenceImageDimensionsUnsupported,
        /// <summary>
        ///
        /// </summary>
        ReferenceMediaDurationUnsupported,
        /// <summary>
        ///
        /// </summary>
        ReferenceMediaTotalDurationUnsupported,
        /// <summary>
        ///
        /// </summary>
        TaskInputConstraint,
        /// <summary>
        ///
        /// </summary>
        VideoDimensionsUnsupported,
        /// <summary>
        ///
        /// </summary>
        VideoMultipleSubjects,
        /// <summary>
        ///
        /// </summary>
        VideoSpeechEditUnsupported,
        /// <summary>
        ///
        /// </summary>
        VideoValidMotionTooShort,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GenerationReasonCodeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GenerationReasonCode value)
        {
            return value switch
            {
                GenerationReasonCode.AudioDurationTooShort => "AUDIO_DURATION_TOO_SHORT",
                GenerationReasonCode.AudioNoSpeech => "AUDIO_NO_SPEECH",
                GenerationReasonCode.AudioReferenceRequiresVisual => "AUDIO_REFERENCE_REQUIRES_VISUAL",
                GenerationReasonCode.AudioSpeakerCountUnsupported => "AUDIO_SPEAKER_COUNT_UNSUPPORTED",
                GenerationReasonCode.ImageAspectRatioUnsupported => "IMAGE_ASPECT_RATIO_UNSUPPORTED",
                GenerationReasonCode.ImageFileSizeUnsupported => "IMAGE_FILE_SIZE_UNSUPPORTED",
                GenerationReasonCode.ImageResolutionUnsupported => "IMAGE_RESOLUTION_UNSUPPORTED",
                GenerationReasonCode.ImageSubjectNotDetected => "IMAGE_SUBJECT_NOT_DETECTED",
                GenerationReasonCode.InputMediaRejected => "INPUT_MEDIA_REJECTED",
                GenerationReasonCode.ModerationCopyright => "MODERATION_COPYRIGHT",
                GenerationReasonCode.ModerationLikeness => "MODERATION_LIKENESS",
                GenerationReasonCode.ModerationMinors => "MODERATION_MINORS",
                GenerationReasonCode.ModerationOutputTransient => "MODERATION_OUTPUT_TRANSIENT",
                GenerationReasonCode.MusicPromptCopyrightPolicy => "MUSIC_PROMPT_COPYRIGHT_POLICY",
                GenerationReasonCode.ReferenceImageDimensionsUnsupported => "REFERENCE_IMAGE_DIMENSIONS_UNSUPPORTED",
                GenerationReasonCode.ReferenceMediaDurationUnsupported => "REFERENCE_MEDIA_DURATION_UNSUPPORTED",
                GenerationReasonCode.ReferenceMediaTotalDurationUnsupported => "REFERENCE_MEDIA_TOTAL_DURATION_UNSUPPORTED",
                GenerationReasonCode.TaskInputConstraint => "TASK_INPUT_CONSTRAINT",
                GenerationReasonCode.VideoDimensionsUnsupported => "VIDEO_DIMENSIONS_UNSUPPORTED",
                GenerationReasonCode.VideoMultipleSubjects => "VIDEO_MULTIPLE_SUBJECTS",
                GenerationReasonCode.VideoSpeechEditUnsupported => "VIDEO_SPEECH_EDIT_UNSUPPORTED",
                GenerationReasonCode.VideoValidMotionTooShort => "VIDEO_VALID_MOTION_TOO_SHORT",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GenerationReasonCode? ToEnum(string value)
        {
            return value switch
            {
                "AUDIO_DURATION_TOO_SHORT" => GenerationReasonCode.AudioDurationTooShort,
                "AUDIO_NO_SPEECH" => GenerationReasonCode.AudioNoSpeech,
                "AUDIO_REFERENCE_REQUIRES_VISUAL" => GenerationReasonCode.AudioReferenceRequiresVisual,
                "AUDIO_SPEAKER_COUNT_UNSUPPORTED" => GenerationReasonCode.AudioSpeakerCountUnsupported,
                "IMAGE_ASPECT_RATIO_UNSUPPORTED" => GenerationReasonCode.ImageAspectRatioUnsupported,
                "IMAGE_FILE_SIZE_UNSUPPORTED" => GenerationReasonCode.ImageFileSizeUnsupported,
                "IMAGE_RESOLUTION_UNSUPPORTED" => GenerationReasonCode.ImageResolutionUnsupported,
                "IMAGE_SUBJECT_NOT_DETECTED" => GenerationReasonCode.ImageSubjectNotDetected,
                "INPUT_MEDIA_REJECTED" => GenerationReasonCode.InputMediaRejected,
                "MODERATION_COPYRIGHT" => GenerationReasonCode.ModerationCopyright,
                "MODERATION_LIKENESS" => GenerationReasonCode.ModerationLikeness,
                "MODERATION_MINORS" => GenerationReasonCode.ModerationMinors,
                "MODERATION_OUTPUT_TRANSIENT" => GenerationReasonCode.ModerationOutputTransient,
                "MUSIC_PROMPT_COPYRIGHT_POLICY" => GenerationReasonCode.MusicPromptCopyrightPolicy,
                "REFERENCE_IMAGE_DIMENSIONS_UNSUPPORTED" => GenerationReasonCode.ReferenceImageDimensionsUnsupported,
                "REFERENCE_MEDIA_DURATION_UNSUPPORTED" => GenerationReasonCode.ReferenceMediaDurationUnsupported,
                "REFERENCE_MEDIA_TOTAL_DURATION_UNSUPPORTED" => GenerationReasonCode.ReferenceMediaTotalDurationUnsupported,
                "TASK_INPUT_CONSTRAINT" => GenerationReasonCode.TaskInputConstraint,
                "VIDEO_DIMENSIONS_UNSUPPORTED" => GenerationReasonCode.VideoDimensionsUnsupported,
                "VIDEO_MULTIPLE_SUBJECTS" => GenerationReasonCode.VideoMultipleSubjects,
                "VIDEO_SPEECH_EDIT_UNSUPPORTED" => GenerationReasonCode.VideoSpeechEditUnsupported,
                "VIDEO_VALID_MOTION_TOO_SHORT" => GenerationReasonCode.VideoValidMotionTooShort,
                _ => null,
            };
        }
    }
}