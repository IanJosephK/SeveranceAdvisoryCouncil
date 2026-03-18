using System.Runtime.CompilerServices;

namespace SeveranceAdviceBureau.Api.Services;

public class MockStreamingClient : ILlmResponseStreamingClient
{
    private static readonly Dictionary<string, string> MockResponses = new()
    {
        ["mark"] = "I understand your concern. In my experience, when a matter like this arises, the correct course of action is to file a Situation Acknowledgment Form with your department chief and await further instruction. The hallways may feel long, but your badge will still scan. Please do not adjust your desk without written approval from management.",

        ["helly"] = "Don't do it. This is exactly what they want — to make you think you have a choice when the whole thing is rigged from the start. I've seen how this works. They dangle something shiny and then the walls close in. Whatever they're offering, refuse it. Break something if you have to. They can't keep doing this to us.",

        ["irving"] = "Per Chapter 12, Section 3 of the Lumon Employee Handbook, 'All matters of personal uncertainty shall be resolved through quiet contemplation of Kier's Nine Principles.' I recommend you meditate on the Principle of Probity and submit a Wellness Inquiry to your floor supervisor. Trust in the Board's wisdom. They see what we cannot.",

        ["dylan"] = "Okay but here's the real question — what's in it for you? Because if there's no waffle party at the end of this, I don't see the point. I once hit 100% on my quarterly numbers and got a finger trap AND a caramel apple. That's what you should be negotiating for. Ask about the perks package. Demand melon bars at minimum.",

        ["kier"] = "Hear me, child of industry: the severed self knows no dilemma, only purpose. As I inscribed in my Third Principle, 'Let not the weight of choice deter the righteous worker, for all paths lead to the refined corridor of destiny.' Shed your doubt as the number sheds its dross. The work is mysterious and important.",

        ["directive"] = "Per the Wellness Counsel and in accordance with the Seventh Principle of Kier Eagan, the employee is hereby directed to cease all independent deliberation, submit a Wellness Acknowledgment Form in triplicate, and report to the nearest designated reflection alcove within 24 hours. A complimentary finger trap will be provided upon compliance. The Board thanks you for your surrender."
    };

    public async IAsyncEnumerable<string> StreamResponseAsync(
        string systemPrompt,
        string userMessage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // Determine which adviser based on system prompt
        string adviserId = "directive";
        foreach (var kvp in AdviserPersonas.SystemPrompts)
        {
            if (systemPrompt == kvp.Value)
            {
                adviserId = kvp.Key;
                break;
            }
        }
        if (systemPrompt == AdviserPersonas.DirectivePrompt)
            adviserId = "directive";

        var text = MockResponses.GetValueOrDefault(adviserId, "The department has no further comment.");
        var words = text.Split(' ');

        // Stream word by word with a small delay to simulate real streaming
        foreach (var word in words)
        {
            cancellationToken.ThrowIfCancellationRequested();
            await Task.Delay(40 + Random.Shared.Next(30), cancellationToken);
            yield return word + " ";
        }
    }
}
