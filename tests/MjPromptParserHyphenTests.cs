using Midjourney.Base.Util;
using Xunit;

namespace Midjourney.Tests
{
    public class MjPromptParserHyphenTests
    {
        [Fact]
        public void EditReferenceWithHyphenatedUrlMatchesTheDiscordEcho()
        {
            // Submitted prompt: reference URLs carry hyphens in host and path.
            var submitted = "a cat reading --sref https://my-ref-bucket.storage.example.com/a-b/c-d.png?X-Date=1 --edit https://images.unsplash.com/photo-1514888286974-6c03e2ca1dba?w=600 --ar 1:1 --v 8.2";
            // Discord echoes shortened links and appends --fast and --seed.
            var echoed = "a cat reading --sref <https://s.mj.run/example-A> --edit <https://s.mj.run/exampleB> --ar 1:1 --v 8.2 --fast --seed 1293697064";

            Assert.Equal("a cat reading", MjPromptParser.Parse(submitted).CleanPrompt);
            Assert.Equal(MjPromptParser.Parse(submitted).CleanPrompt, MjPromptParser.Parse(echoed).CleanPrompt);
        }

        [Fact]
        public void HyphenatedWordsInsideAValueStayInThatValue()
        {
            var result = MjPromptParser.Parse("portrait --no red-hat, blue-scarf --v 7");
            Assert.Equal("portrait", result.CleanPrompt);
            Assert.Contains(result.Parameters, p => p.Name == "no" && p.Value == "red-hat, blue-scarf");
        }
    }
}
