
using System.Collections.Immutable;

namespace Lilith.Abstractions;

public sealed record ModuleDescriptor(
    string Id,
    ImmutableArray<string> Requires,
    ImmutableArray<string> Provides
);