// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using Jeebs.Auth.Data.Ids;

namespace Mileage.Domain;

/// <summary>
/// Specifies a class has a 'UserId' property
/// </summary>
public interface IWithUserId
{
	/// <summary>
	/// User ID
	/// </summary>
	AuthUserId UserId { get; init; }
}
