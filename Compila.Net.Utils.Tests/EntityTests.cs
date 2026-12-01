using Compila.Net.Utils.Entity;

namespace Compila.Net.Utils.Tests;

public class EntityTests
{
	private sealed class User : Identity
	{
		public User() { }
		public User(Guid id) : base(id) { }
	}

	private sealed class Product : Identity
	{
		public Product(Guid id) : base(id) { }
	}

	[Fact]
	public void Identity_Equals_NullOrOtherType_ReturnsFalse()
	{
		var user = new User();

		Assert.False(user.Equals(null));
		Assert.False(user.Equals("not an identity"));
	}

	[Fact]
	public void Identity_SameId_AreEqualWithSameHashCode()
	{
		var id = Guid.NewGuid();
		Identity a = new User(id);
		Identity b = new Product(id);

		Assert.True(a.Equals(b));
		Assert.Equal(a.GetHashCode(), b.GetHashCode());
	}

	[Fact]
	public void Identity_WorksInHashSet()
	{
		var id = Guid.NewGuid();
		var set = new HashSet<Identity> { new User(id) };

		Assert.Contains(new User(id), set);
		Assert.DoesNotContain(new User(), set);
	}

	[Fact]
	public void Identity_ToString_IncludesTypeAndId()
	{
		var id = Guid.NewGuid();

		Assert.Equal($"User [Id={id}]", new User(id).ToString());
	}
}
