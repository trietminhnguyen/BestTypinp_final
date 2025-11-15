using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BestTyping.Models.DTO
{
    public class ChatRequest
    {
        public string Model { get; set; }
        public int MaxTokens { get; set; }
        public Message[] Messages { get; set; }
    }

    public class Message
    {
        public string Role { get; set; }
        public string Content { get; set; }
    }
    public class GeminiResponse
    {
        public Candidate[] Candidates { get; set; }
        public UsageMetadata UsageMetadata { get; set; }
        public string ModelVersion { get; set; }
    }

    public class Candidate
    {
        public Content Content { get; set; }
        public string FinishReason { get; set; }
        public int Index { get; set; }
        public SafetyRating[] SafetyRatings { get; set; }
    }

    public class Content
    {
        [JsonProperty("parts")]
        public Part[] Parts { get; set; }
        [JsonProperty("role")]
        public string Role { get; set; }
    }

    public class Part
    {
        [JsonProperty("text")]
        public string Text { get; set; }
    }

    public class UsageMetadata
    {
        public int PromptTokenCount { get; set; }
        public int CandidatesTokenCount { get; set; }
        public int TotalTokenCount { get; set; }
    }

    public class SafetyRating
    {
        public string Category { get; set; }
        public string Probability { get; set; }
    }
    public class SystemInstruction
    {
        [JsonProperty("parts")]
        public Part Parts { get; set; }

    }
    public class Request
    {
        [JsonProperty("contents")]
        public List<Content> Contents { get; set; }

        [JsonProperty("system_instruction")]
        public SystemInstruction SystemInstruction { get; set; }

    }
    public class Response
    {
        [JsonProperty("candidates")]
        public List<Candidate> Candidates;

        [JsonProperty("usageMetadata")]
        public UsageMetadata UsageMetadata;
    }
}