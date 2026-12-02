// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using Jeebs.Auth.Data.Ids;
using Jeebs.Data;
using Mileage.Persistence.Common.Ids;

namespace Mileage.Persistence.Entities;

/// <summary>
/// Settings entity
/// </summary>
public sealed record class SettingsEntity : IWithVersion<SettingsId, long>
{
	/// <summary>
	/// Settings ID
	/// </summary>
	public SettingsId Id { get; init; } = new();

	/// <summary>
	/// Version
	/// </summary>
	public long Version { get; set; }

	/// <summary>
	/// User ID
	/// </summary>
	public AuthUserId UserId { get; init; } = new();

	/// <summary>
	/// Default Car to be used for new journeys
	/// </summary>
	public CarId? DefaultCarId { get; init; }

	/// <summary>
	/// Default Place to be used as the from (start) place for new journeys
	/// </summary>
	public PlaceId? DefaultFromPlaceId { get; set; }

	/// <summary>
	/// Default Rate to be used for new journeys
	/// </summary>
	public RateId? DefaultRateId { get; set; }
}
