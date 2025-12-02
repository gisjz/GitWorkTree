using GitWorktree.Api.Data;

namespace GitWorktree.Api.Factories;

public interface ISampleDataFactory
{
    void Initialize(BookstoreContext context);
}
