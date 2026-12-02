// Mileage: Journey Tracker
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2022

using Jeebs.Cqrs;
using Mileage.Persistence.Common.Ids;

namespace Mileage.Domain.SaveCar.Internals;

/// <inheritdoc cref="UpdateCarHandler"/>
/// <param name="Id">Car ID</param>
/// <param name="Version">Entity Version</param>
/// <param name="Description">Description</param>
/// <param name="NumberPlate">Number Plate</param>
/// <param name="IsDisabled"></param>
internal sealed record class UpdateCarCommand(
	CarId Id,
	long Version,
	string Description,
	string? NumberPlate,
	bool IsDisabled
) : Command, IWithId<CarId, long>
{
	/// <summary>
	/// Create from a <see cref="SaveCarQuery"/>
	/// </summary>
	/// <param name="carId"></param>
	/// <param name="query"></param>
	public UpdateCarCommand(CarId carId, SaveCarQuery query) : this(
		Id: carId,
		Version: query.Version,
		Description: query.Description.Trim(),
		NumberPlate: query.NumberPlate?.Trim(),
		IsDisabled: query.IsDisabled
	)
	{ }
}
