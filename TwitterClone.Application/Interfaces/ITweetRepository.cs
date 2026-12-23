using TwitterClone.Coursework.Domain.Entities;

namespace TwitterClone.Coursework.Application.Interfaces;

public interface ITweetRepository
{
    IReadOnlyCollection<Tweet> GetAll(Guid? authorId = null);
    Tweet? GetById(Guid id);
    Tweet Add(Tweet tweet);
    bool Delete(Guid id);
}
