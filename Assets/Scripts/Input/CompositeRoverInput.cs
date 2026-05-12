using System.Collections.Generic;

namespace Vehicle.Input
{
    public sealed class CompositeRoverInput : IRoverInput
    {
        private readonly IReadOnlyList<IRoverInput> sources;

        public CompositeRoverInput(IReadOnlyList<IRoverInput> sources)
        {
            this.sources = sources;
        }

        public RoverInputSample Read()
        {
            if (sources == null) return RoverInputSample.Zero;

            for (int i = 0; i < sources.Count; i++)
            {
                var sample = sources[i].Read();
                if (sample.IsActive()) return sample;
            }
            return RoverInputSample.Zero;
        }
    }
}
