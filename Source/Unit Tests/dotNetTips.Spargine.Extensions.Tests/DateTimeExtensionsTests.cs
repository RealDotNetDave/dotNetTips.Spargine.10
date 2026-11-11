// ***********************************************************************
// Assembly         : DotNetTips.Spargine.Extensions.Tests
// Author           : David McCarter
// Created          : 12-17-2020
//
// Last Modified By : Copilot Agent
// Last Modified On : 11-11-2026
// ***********************************************************************
// <copyright file="DateTimeExtensionsTests.cs" company="dotNetTips.com - McCarter Consulting">
//     Copyright (c) David McCarter - dotNetTips.com. All rights reserved.
// </copyright>
// <summary></summary>
// ***********************************************************************
using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using DotNetTips.Spargine.Core;
using DotNetTips.Spargine.Core.Devices;

//'![](7050BB9CE02F97B17501B57A581147A7.png;https://bit.ly/Spargine ;;0.01188,0.01188)

namespace DotNetTips.Spargine.Extensions.Tests;

[ExcludeFromCodeCoverage]
[TestClass]
public class DateTimeExtensionsTests
{

	[TestMethod]
	public void DateTimeClamp_ValueAboveMaximum_ReturnsMaximum()
	{
		var value = new DateTime(2026, 2, 1);
		var minimum = new DateTime(2026, 1, 1);
		var maximum = new DateTime(2026, 1, 31);

		var result = value.Clamp(minimum, maximum);

		Assert.AreEqual(maximum, result);
	}

	[TestMethod]
	public void DateTimeClamp_ValueBelowMinimum_ReturnsMinimum()
	{
		var value = new DateTime(2025, 12, 31);
		var minimum = new DateTime(2026, 1, 1);
		var maximum = new DateTime(2026, 1, 31);

		var result = value.Clamp(minimum, maximum);

		Assert.AreEqual(minimum, result);
	}

	[TestMethod]
	public void DateTimeClamp_ValueWithinRange_ReturnsValue()
	{
		var value = new DateTime(2026, 1, 15);
		var minimum = new DateTime(2026, 1, 1);
		var maximum = new DateTime(2026, 1, 31);

		var result = value.Clamp(minimum, maximum);

		Assert.AreEqual(value, result);
	}

	[TestMethod]
	public void DateTimeClamp_WithInvalidRange_ThrowsArgumentOutOfRangeException()
	{
		var value = new DateTime(2026, 1, 15);
		var minimum = new DateTime(2026, 2, 1);
		var maximum = new DateTime(2026, 1, 1);

		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => value.Clamp(minimum, maximum));
	}

	[TestMethod]
	public void DateTimeIntersectsTest()
	{
		var now = Clock.LocalTime;

		var result = now.Intersects(endDate: now.AddDays(100), intersectingStartDate: now.AddDays(1), intersectingEndDate: now.AddDays(10));

		//PrintResult(result, nameof(this.DateTimeIntersectsTest));

		Assert.IsTrue(result);
	}

	[TestMethod]
	public void DateTimeIsInRangeTest()
	{
		var now = Clock.LocalTime;

		var result = now.IsInRange(beginningTime: new DateTime(1970), endTime: now.AddDays(10));

		//PrintResult(result, nameof(this.DateTimeIsInRangeTest));

		Assert.IsTrue(result);
	}

	[TestMethod]
	public void DateTimeLocalTimeFromUtcTest()
	{
		var now = DateTime.Now;

		var result = now.LocalTimeFromUtc(timezoneFromUtc: -5);

		//PrintResult(result, nameof(this.DateTimeLocalTimeFromUtcTest));

		Assert.IsTrue(result >= now);
	}

	[TestMethod]
	public void DateTimeMaxTest()
	{
		var now = Clock.LocalTime;

		var result = now.Max(now.Subtract(new TimeSpan(1, 0, 0, 0)));

		//PrintResult(result, nameof(this.DateTimeMaxTest));

		Assert.IsTrue(result == now);
	}

	[TestMethod]
	public void DateTimeOffsetGetLastDayOfWeekTest()
	{
		var result = DateTimeOffset.Now.GetLastDayOfWeek(DayOfWeek.Monday);

		//PrintResult(result, nameof(this.DateTimeOffsetGetLastDayOfWeekTest));

		Assert.IsTrue(result <= Clock.LocalTime);
	}

	[TestMethod]
	public void DateTimeOffsetGetNextDayOfWeekTest()
	{
		var result = DateTimeOffset.Now.GetNextDayOfWeek(DayOfWeek.Monday);

		//PrintResult(result, nameof(this.DateTimeOffsetGetNextDayOfWeekTest));

		Assert.IsTrue(result >= Clock.LocalTime);
	}

	[TestMethod]
	public void DateTimeOffsetIntersectsTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.Intersects(now.AddDays(100), now.AddDays(1), now.AddDays(10));

		//PrintResult(result, nameof(this.DateTimeOffsetIntersectsTest));

		Assert.IsTrue(result);
	}

	[TestMethod]
	public void DateTimeOffsetIsInRangeTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.IsInRange(now.Subtract(new TimeSpan(1, 0, 0, 0)), now.AddDays(10));

		//PrintResult(result, nameof(this.DateTimeOffsetIsInRangeTest));

		Assert.IsTrue(result);
	}

	[TestMethod]
	public void DateTimeOffsetMaxTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.Max(now.Subtract(new TimeSpan(1, 0, 0, 0)));

		//PrintResult(result, nameof(this.DateTimeOffsetMaxTest));

		Assert.IsTrue(result == now);
	}

	[TestMethod]
	public void DateTimeOffsetNextDayOfTheWeekTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.GetNextDayOfWeek(DayOfWeek.Sunday);

		//PrintResult(result, nameof(this.DateTimeOffsetNextDayOfTheWeekTest));

		Assert.IsTrue(result >= now);
	}

	[TestMethod]
	public void DateTimeOffsetTimeUntilNextHourTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.TimeUntilNextHour();

		Assert.IsLessThanOrEqualTo(60, result.TotalMinutes);
	}

	[TestMethod]
	public void DateTimeOffsetTimeUntilNextMinuteTest()
	{
		var now = DateTimeOffset.Now;

		var result = now.TimeUntilNextMinute();

		Assert.IsLessThanOrEqualTo(60, result.TotalSeconds);
	}

	[TestMethod]
	public void DateTimeOffsetToFriendlyStringTest()
	{
		var result = DateTimeOffset.Now.ToFriendlyDateString();

		//PrintResult(result, nameof(this.DateTimeOffsetToFriendlyStringTest));

		Assert.IsTrue(string.IsNullOrEmpty(result) is false);
	}

	[TestMethod]
	public void DateTimeSubtractTest()
	{
		var now = Clock.LocalTime;
		var timeSpan = new TimeSpan(1, 0, 0, 0);

		var result = now.Subtract(timeSpan);

		Assert.AreEqual(now.Add(-timeSpan), result);
	}

	[TestMethod]
	public void DateTimeTimeUntilNextHourTest()
	{
		var now = Clock.LocalTime;

		var result = now.TimeUntilNextHour();

		Assert.IsLessThanOrEqualTo(60, result.TotalMinutes);
	}

	[TestMethod]
	public void DateTimeTimeUntilNextMinuteTest()
	{
		var now = Clock.LocalTime;

		var result = now.TimeUntilNextMinute();

		Assert.IsLessThanOrEqualTo(60, result.TotalSeconds);
	}

	[TestMethod]
	public void DateTimeToFormattedStringTest()
	{
		var now = DateTime.Now;

		var result = now.ToFormattedString(DateTimeFormat.FullDateLongTime);

		//PrintResult(result, nameof(DateTimeFormat.FullDateLongTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.FullDateShortTime);

		//PrintResult(result, nameof(DateTimeFormat.FullDateShortTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.FullDateTime);

		//PrintResult(result, nameof(DateTimeFormat.FullDateTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.GeneralDateLongTime);

		//PrintResult(result, nameof(DateTimeFormat.GeneralDateLongTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.GeneralDateShortTime);

		//PrintResult(result, nameof(DateTimeFormat.GeneralDateShortTime));

		Assert.IsGreaterThan(5, result.Length);


		Assert.IsGreaterThan(5, result.Length);

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.LongDate);

		//PrintResult(result, nameof(DateTimeFormat.LongDate));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.LongTime);

		//PrintResult(result, nameof(DateTimeFormat.LongTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.MonthDay);

		//PrintResult(result, nameof(DateTimeFormat.MonthDay));

		Assert.IsGreaterThan(4, result.Length);

		result = now.ToFormattedString(DateTimeFormat.RFC1123);

		//PrintResult(result, nameof(DateTimeFormat.RFC1123));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.RoundTripDateTime);

		//PrintResult(result, nameof(DateTimeFormat.RoundTripDateTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.ShortDate);

		//PrintResult(result, nameof(DateTimeFormat.ShortDate));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.ShortTime);

		//PrintResult(result, nameof(DateTimeFormat.ShortTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.SortableDateTime);

		//PrintResult(result, nameof(DateTimeFormat.SortableDateTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.UniversalFullDateTime);

		//PrintResult(result, nameof(DateTimeFormat.UniversalFullDateTime));

		Assert.IsGreaterThan(5, result.Length);

		result = now.ToFormattedString(DateTimeFormat.MonthYear);

		//PrintResult(result, nameof(DateTimeFormat.MonthYear));

		Assert.IsGreaterThan(5, result.Length);
	}

	[TestMethod]
	public void DateTimeToFriendlyStringTest()
	{
		var result = Clock.LocalTime.ToFriendlyDateString();

		//PrintResult(result, nameof(this.DateTimeToFriendlyStringTest));

		Assert.IsTrue(string.IsNullOrEmpty(result) is false);
	}

	[TestMethod]
	public void EndOfDay_ReturnsLastTickForDateTime()
	{
		var value = new DateTime(2026, 7, 9, 13, 14, 15, DateTimeKind.Utc);

		var result = value.EndOfDay();

		Assert.AreEqual(new DateTime(2026, 7, 9, 23, 59, 59, 999, DateTimeKind.Utc).AddTicks(9999), result);
	}

	[TestMethod]
	public void EndOfDay_ReturnsLastTickForDateTimeOffset()
	{
		var value = new DateTimeOffset(2026, 7, 9, 13, 14, 15, TimeSpan.FromHours(-4));

		var result = value.EndOfDay();

		Assert.AreEqual(new DateTimeOffset(2026, 7, 9, 23, 59, 59, 999, TimeSpan.FromHours(-4)).AddTicks(9999), result);
	}

	[TestMethod]
	public void GetLastDayOfWeek_InputDayAfterTarget_ReturnsPreviousOccurrence()
	{
		var monday = new DateTimeOffset(2024, 1, 8, 0, 0, 0, TimeSpan.Zero);

		var result = monday.GetLastDayOfWeek(DayOfWeek.Friday);

		Assert.AreEqual(new DateTimeOffset(2024, 1, 5, 0, 0, 0, TimeSpan.Zero), result);
	}

	[TestMethod]
	public void GetLastDayOfWeek_InputDayLessThanOrEqualTarget_Works()
	{
		// Monday (DayOfWeek=1) looking for Friday (DayOfWeek=5): input <= target, hits else branch
		var monday = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero); // 2024-01-01 is a Monday

		var result = monday.GetLastDayOfWeek(DayOfWeek.Friday);

		Assert.AreEqual(DayOfWeek.Friday, result.DayOfWeek);
		Assert.IsTrue(result < monday);
	}

	[TestMethod]
	public void GetLastDayOfWeekTest()
	{
		var dateTime = DateTimeOffset.Parse("1/1/2020");

		var result = dateTime.GetLastDayOfWeek(DayOfWeek.Sunday);

		Assert.AreEqual(DayOfWeek.Sunday, result.DayOfWeek);
	}

	[TestMethod]
	public void GetNextDayOfWeek_InputDayLessThanTarget_Works()
	{
		// Monday (DayOfWeek=1) looking for Friday (DayOfWeek=5): input < target, hits if branch
		var monday = new DateTimeOffset(2024, 1, 1, 0, 0, 0, TimeSpan.Zero); // 2024-01-01 is a Monday

		var result = monday.GetNextDayOfWeek(DayOfWeek.Friday);

		Assert.AreEqual(DayOfWeek.Friday, result.DayOfWeek);
		Assert.IsTrue(result > monday);
	}

	[TestMethod]
	public void GetNextDayOfWeek_InputMatchesTarget_ReturnsNextWeek()
	{
		var monday = new DateTimeOffset(2024, 1, 8, 0, 0, 0, TimeSpan.Zero);

		var result = monday.GetNextDayOfWeek(DayOfWeek.Monday);

		Assert.AreEqual(new DateTimeOffset(2024, 1, 15, 0, 0, 0, TimeSpan.Zero), result);
	}

	[TestMethod]
	public void GetNextDayOfWeekTest()
	{
		var dateTime = DateTimeOffset.Parse("1/1/2020");

		var result = dateTime.GetNextDayOfWeek(DayOfWeek.Tuesday);

		Assert.AreEqual(DayOfWeek.Tuesday, result.DayOfWeek);
	}

	[TestMethod]
	public void GetWeekOfTheYear_DateOnly_CoversAllWeeks()
	{
		for (int month = 1; month <= 12; month++)
		{
			for (int day = 1; day <= DateTime.DaysInMonth(2024, month); day++)
			{
				var date = new DateOnly(2024, month, day);
				var week = DateTimeExtensions.GetWeekOfTheYear(date);
				Assert.IsGreaterThan(0, week);
			}
		}
	}

	[TestMethod]
	public void GetWeekOfTheYear_DateOnly_Works()
	{
		var date = new DateOnly(2024, 1, 1);
		var week = DateTimeExtensions.GetWeekOfTheYear(date);
		Assert.IsGreaterThan(0, week);
	}

	[TestMethod]
	public void GetWeekOfTheYear_DateTime_CoversAllWeeks()
	{
		for (int month = 1; month <= 12; month++)
		{
			for (int day = 1; day <= DateTime.DaysInMonth(2024, month); day++)
			{
				var date = new DateTime(2024, month, day);
				var week = DateTimeExtensions.GetWeekOfTheYear(date);
				Assert.IsGreaterThan(0, week);
			}
		}
	}

	[TestMethod]
	public void GetWeekOfTheYear_DateTime_Works()
	{
		var date = new DateTime(2024, 1, 1);
		var week = DateTimeExtensions.GetWeekOfTheYear(date);
		Assert.IsGreaterThan(0, week);
	}

	[TestMethod]
	public void GetWeeksInTheYear_CoversTypicalYears()
	{
		Assert.AreEqual(52, DateTimeExtensions.GetWeeksInTheYear(2023));
		Assert.IsTrue(DateTimeExtensions.GetWeeksInTheYear(2020) == 52 || DateTimeExtensions.GetWeeksInTheYear(2020) == 53);
	}

	[TestMethod]
	public void GetWeeksInTheYear_Works()
	{
		var year = 2024;
		var weeks = DateTimeExtensions.GetWeeksInTheYear(year);
		Assert.IsTrue(weeks == 52 || weeks == 53);
	}

	[TestMethod]
	public void GetYear_DateOnly_And_DateTime()
	{
		var dateOnly = new DateOnly(2022, 5, 1);
		var dateTime = new DateTime(2022, 5, 1);
		Assert.AreEqual(2022, DateTimeExtensions.GetYear(dateOnly));
		Assert.AreEqual(2022, DateTimeExtensions.GetYear(dateTime));
	}

	[TestMethod]
	public void GetYear_DateOnly_Works()
	{
		var date = new DateOnly(2024, 1, 1);
		var year = DateTimeExtensions.GetYear(date);
		Assert.AreEqual(2024, year);
	}

	[TestMethod]
	public void GetYear_DateTime_Works()
	{
		var date = new DateTime(2024, 1, 1);
		var year = DateTimeExtensions.GetYear(date);
		Assert.AreEqual(2024, year);
	}

	[TestMethod]
	public void GetYearEnd_Works()
	{
		var year = 2024;
		var end = DateTimeExtensions.GetYearEnd(year);
		Assert.AreEqual(year, end.Year);
	}

	[TestMethod]
	public void GetYearStart_Works()
	{
		var year = 2024;
		var start = DateTimeExtensions.GetYearStart(year);
		Assert.AreEqual(year, start.Year);
	}

	[TestMethod]
	public void Intersects_DateTime_NonOverlapping_ReturnsFalse()
	{
		var now = Clock.LocalTime;

		var result = now.Intersects(endDate: now.AddDays(5), intersectingStartDate: now.AddDays(10), intersectingEndDate: now.AddDays(20));

		Assert.IsFalse(result);
	}

	[TestMethod]
	public void Intersects_DateTimeOffset_NonOverlapping_ReturnsFalse()
	{
		var now = DateTimeOffset.Now;

		var result = now.Intersects(now.AddDays(5), now.AddDays(10), now.AddDays(20));

		Assert.IsFalse(result);
	}

	[TestMethod]
	public void Intersects_DateTimeRangeBeforeOtherRange_ReturnsFalse()
	{
		var start = new DateTime(2026, 1, 10);
		var end = new DateTime(2026, 1, 20);
		var offsetStart = new DateTimeOffset(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);
		var offsetEnd = new DateTimeOffset(2026, 1, 20, 0, 0, 0, TimeSpan.Zero);

		var result = start.Intersects(end, new DateTime(2026, 1, 1), new DateTime(2026, 1, 9));
		var offsetResult = offsetStart.Intersects(offsetEnd, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 1, 9, 0, 0, 0, TimeSpan.Zero));

		Assert.IsFalse(result);
		Assert.IsFalse(offsetResult);
	}

	[TestMethod]
	public void IsInRange_AboveUpperBound_ReturnsFalse()
	{
		var dateTime = new DateTime(2026, 1, 2);
		var dateTimeOffset = new DateTimeOffset(2026, 1, 2, 0, 0, 0, TimeSpan.Zero);
		var timeSpan = TimeSpan.FromHours(2);

		Assert.IsFalse(dateTime.IsInRange(new DateTime(2026, 1, 1), new DateTime(2026, 1, 1)));
		Assert.IsFalse(dateTimeOffset.IsInRange(DateTimeOffset.MinValue, new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)));
		Assert.IsFalse(timeSpan.IsInRange(TimeSpan.Zero, TimeSpan.FromHours(1)));
	}

	[TestMethod]
	public void IsInRange_DateTime_OutOfRange_ReturnsFalse()
	{
		var now = Clock.LocalTime;

		var result = now.IsInRange(beginningTime: now.AddDays(1), endTime: now.AddDays(10));

		Assert.IsFalse(result);
	}

	[TestMethod]
	public void IsInRange_DateTimeOffset_Works()
	{
		var now = DateTimeOffset.Now;
		Assert.IsTrue(now.IsInRange(now.AddDays(-1), now.AddDays(1)));
		Assert.IsFalse(now.IsInRange(now.AddDays(1), now.AddDays(2)));
	}

	[TestMethod]
	public void IsInRange_TimeSpan_Works()
	{
		var now = TimeSpan.FromHours(10);
		Assert.IsTrue(now.IsInRange(TimeSpan.FromHours(5), TimeSpan.FromHours(15)));
		Assert.IsFalse(now.IsInRange(TimeSpan.FromHours(11), TimeSpan.FromHours(15)));
	}

	[TestMethod]
	public void IsInRangeThrowsException_ThrowsForOutOfRange()
	{
		var now = DateTime.Now;
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => now.IsInRangeThrowsException(now.AddDays(1), now.AddDays(2), "param"));
		var ts = TimeSpan.FromDays(1);
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => ts.IsInRangeThrowsException(ts.Add(TimeSpan.FromDays(2)), ts.Add(TimeSpan.FromDays(3)), "param"));
		var dto = DateTimeOffset.Now;
		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => dto.IsInRangeThrowsException(dto.AddDays(1), dto.AddDays(2), "param"));
	}

	[TestMethod]
	public void IsInRangeThrowsExceptionTestDateTime()
	{
		var now = DateTime.Now;

		var result1 = now.IsInRangeThrowsException(now.Subtract(new TimeSpan(days: 1, hours: 0, minutes: 0, seconds: 0)), now.AddDays(value: 1), paramName: "TEST");

		Assert.IsTrue(result1);

		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => now.IsInRangeThrowsException(now.AddDays(1), now.AddDays(5), "TEST"));
	}

	[TestMethod]
	public void IsInRangeThrowsExceptionTestDateTimeOffset()
	{
		var now = DateTimeOffset.Now;

		var result1 = now.IsInRangeThrowsException(now.Subtract(new TimeSpan(1, 0, 0, 0)), now.AddDays(1), "TEST");

		Assert.IsTrue(result1);

		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => now.IsInRangeThrowsException(now.AddDays(1), now.AddDays(5), "TEST"));
	}

	[TestMethod]
	public void IsInRangeThrowsExceptionTestTimeSpan()
	{
		var now = TimeSpan.FromDays(5);

		var result1 = now.IsInRangeThrowsException(now.Subtract(new TimeSpan(1, 0, 0, 0)), now.Add(TimeSpan.FromDays(10)), "TEST");

		Assert.IsTrue(result1);

		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => now.IsInRangeThrowsException(now.Add(new TimeSpan(10, 0, 0, 0)), new TimeSpan(20, 0, 0, 0), "TEST"));
	}

	[TestMethod]
	public void LocalTimeFromUtc_Works()
	{
		var utc = DateTime.UtcNow;
		var local = utc.LocalTimeFromUtc(0);
		Assert.AreEqual(utc.ToUniversalTime(), local);
	}

	[TestMethod]
	public void Max_DateTime_CompareToIsGreater_ReturnsCompareTo()
	{
		var now = Clock.LocalTime;
		var later = now.AddDays(1);

		var result = now.Max(later);

		Assert.AreEqual(later, result);
	}

	[TestMethod]
	public void Max_DateTimeOffset_Works()
	{
		var now = DateTimeOffset.Now;
		var earlier = now.AddDays(-1);
		Assert.AreEqual(now, now.Max(earlier));
		Assert.AreEqual(now, earlier.Max(now));
	}

	[TestMethod]
	public void RoundToNearestMultiple_DateTime_RoundsToNearestInterval()
	{
		var input = new DateTime(2026, 1, 1, 10, 7, 0, DateTimeKind.Utc);

		var result = input.RoundToNearestMultiple(TimeSpan.FromMinutes(15));

		Assert.AreEqual(new DateTime(2026, 1, 1, 10, 0, 0, DateTimeKind.Utc), result);
	}

	[TestMethod]
	public void RoundToNearestMultiple_Midpoint_RoundsUpAndPreservesKind()
	{
		var input = new DateTime(2026, 1, 1, 10, 7, 30, DateTimeKind.Utc);

		var result = input.RoundToNearestMultiple(TimeSpan.FromMinutes(15));

		Assert.AreEqual(new DateTime(2026, 1, 1, 10, 15, 0, DateTimeKind.Utc), result);
		Assert.AreEqual(DateTimeKind.Utc, result.Kind);
	}

	[TestMethod]
	public void RoundToNearestMultiple_WithInvalidMultiple_ThrowsArgumentOutOfRangeException()
	{
		var input = DateTime.UtcNow;

		_ = Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => input.RoundToNearestMultiple(TimeSpan.Zero));
	}

	[TestMethod]
	public void StartOfDay_ReturnsMidnightForDateTime()
	{
		var value = new DateTime(2026, 7, 9, 13, 14, 15, DateTimeKind.Utc);

		var result = value.StartOfDay();

		Assert.AreEqual(new DateTime(2026, 7, 9, 0, 0, 0, DateTimeKind.Utc), result);
	}

	[TestMethod]
	public void StartOfDay_ReturnsMidnightForDateTimeOffset()
	{
		var value = new DateTimeOffset(2026, 7, 9, 13, 14, 15, TimeSpan.FromHours(-4));

		var result = value.StartOfDay();

		Assert.AreEqual(new DateTimeOffset(2026, 7, 9, 0, 0, 0, TimeSpan.FromHours(-4)), result);
	}

	[TestMethod]
	public void Subtract_Works()
	{
		var now = DateTime.UtcNow;
		var ts = TimeSpan.FromHours(1);
		var result = now.Subtract(ts);
		Assert.IsTrue(result < now);
	}

	[TestMethod]
	public void TimeSpanIsInRangeTest()
	{
		var now = new TimeSpan(3, 0, 0, 0);

		var result = now.IsInRange(now.Subtract(new TimeSpan(1, 0, 0, 0)), now.Multiply(10));

		//PrintResult(result, nameof(this.TimeSpanIsInRangeTest));

		Assert.IsTrue(result);
	}

	[TestMethod]
	public void TimeUntilNextHour_And_Minute_Coverage()
	{
		var now = DateTime.Now;
		var dto = DateTimeOffset.Now;
		var hour = now.TimeUntilNextHour();
		var min = now.TimeUntilNextMinute();
		var hourDto = dto.TimeUntilNextHour();
		var minDto = dto.TimeUntilNextMinute();
		Assert.IsTrue(hour.TotalMinutes <= 60 && hour.TotalMinutes > 0);
		Assert.IsTrue(min.TotalSeconds <= 60 && min.TotalSeconds > 0);
		Assert.IsTrue(hourDto.TotalMinutes <= 60 && hourDto.TotalMinutes > 0);
		Assert.IsTrue(minDto.TotalSeconds <= 60 && minDto.TotalSeconds > 0);
	}

	[TestMethod]
	public void ToDateOnly_ReturnsDateComponent()
	{
		var value = new DateTime(2026, 7, 9, 13, 14, 15, DateTimeKind.Utc);

		var result = value.ToDateOnly();

		Assert.AreEqual(new DateOnly(2026, 7, 9), result);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_AllFormats_ReturnsNonEmptyStrings()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);
		var formats = new[]
		{
		DateTimeFormat.FullDateLongTime,
		DateTimeFormat.FullDateShortTime,
		DateTimeFormat.FullDateTime,
		DateTimeFormat.GeneralDateLongTime,
		DateTimeFormat.GeneralDateShortTime,
		DateTimeFormat.LongDate,
		DateTimeFormat.LongTime,
		DateTimeFormat.MonthDay,
		DateTimeFormat.MonthYear,
		DateTimeFormat.RFC1123,
		DateTimeFormat.RoundTripDateTime,
		DateTimeFormat.ShortDate,
		DateTimeFormat.ShortTime,
		DateTimeFormat.SortableDateTime,
		DateTimeFormat.IsoDate,
		DateTimeFormat.IsoDateTime
	};

		// Act & Assert
		foreach (var format in formats)
		{
			var result = input.ToFormattedString(format);
			Assert.IsNotNull(result, $"Format {format.DisplayName} returned null");
			Assert.IsGreaterThan(0, result.Length, $"Format {format.DisplayName} returned empty string");
		}
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_FullDateLongTime_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);

		// Act
		var result = input.ToFormattedString(DateTimeFormat.FullDateLongTime);

		// Assert
		Assert.IsNotNull(result);
		Assert.IsGreaterThan(10, result.Length);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_IsoDate_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);

		// Act
		var result = input.ToFormattedString(DateTimeFormat.IsoDate);

		// Assert
		Assert.AreEqual("2025-06-15", result);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_IsoDateTime_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);

		// Act
		var result = input.ToFormattedString(DateTimeFormat.IsoDateTime);

		// Assert
		Assert.AreEqual("2025-06-15T14:30:45", result);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_LongTime_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);

		// Act
		var result = input.ToFormattedString(DateTimeFormat.LongTime);

		// Assert
		Assert.IsNotNull(result);
		Assert.IsGreaterThan(5, result.Length);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_NullFormat_ThrowsArgumentNullException()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);
		DateTimeFormat nullFormat = null;

		// Act & Assert
		Assert.ThrowsExactly<ArgumentNullException>(() => input.ToFormattedString(nullFormat));
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_RoundTripDateTime_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.FromHours(-5));

		// Act
		var result = input.ToFormattedString(DateTimeFormat.RoundTripDateTime);

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.Contains("2025"));
		Assert.IsTrue(result.Contains("-05:00") || result.Contains("+"));
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_ShortDate_ReturnsFormattedString()
	{
		// Arrange
		var input = new DateTimeOffset(2025, 6, 15, 14, 30, 45, TimeSpan.Zero);

		// Act
		var result = input.ToFormattedString(DateTimeFormat.ShortDate);

		// Assert
		Assert.IsNotNull(result);
		Assert.IsGreaterThan(5, result.Length);
	}

	[TestMethod]
	public void ToFormattedString_DateTimeOffset_WithDifferentTimeZones_ReturnsCorrectFormat()
	{
		// Arrange
		var utcInput = new DateTimeOffset(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);
		var estInput = new DateTimeOffset(2025, 6, 15, 12, 0, 0, TimeSpan.FromHours(-5));

		// Act
		var utcResult = utcInput.ToFormattedString(DateTimeFormat.RoundTripDateTime);
		var estResult = estInput.ToFormattedString(DateTimeFormat.RoundTripDateTime);

		// Assert
		Assert.IsTrue(utcResult.Contains("+00:00") || utcResult.EndsWith("Z"));
		Assert.IsTrue(estResult.Contains("-05:00"));
	}

	[TestMethod]
	public void ToFriendlyDateString_CoversTodayAndYesterday()
	{
		var today = DateTime.Today.AddHours(10);
		var yesterday = DateTime.Today.AddDays(-1).AddHours(10);
		var other = DateTime.Today.AddDays(-3).AddHours(10);

		var strToday = today.ToFriendlyDateString();
		Assert.Contains("Today", strToday);

		var strYesterday = yesterday.ToFriendlyDateString();
		Assert.Contains("Yesterday", strYesterday);

		var strOther = other.ToFriendlyDateString();
		Assert.IsFalse(string.IsNullOrEmpty(strOther));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTime_ExactlySixDaysAgo_ReturnsLongDate()
	{
		var input = DateTime.Today.AddDays(-6).AddHours(15);

		var result = input.ToFriendlyDateString();
		var expectedDate = input.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongDatePattern, CultureInfo.CurrentCulture);

		Assert.StartsWith(expectedDate, result);
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTime_OlderThanSixDays_ReturnsLongDate()
	{
		var oldDate = DateTime.Today.AddDays(-10).AddHours(15);

		var result = oldDate.ToFriendlyDateString();

		Assert.IsFalse(string.IsNullOrEmpty(result));
		Assert.IsTrue(result.Contains("@"));
		Assert.IsFalse(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
		Assert.IsFalse(result.StartsWith("Yesterday", StringComparison.OrdinalIgnoreCase));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_ContainsTimeInLowerCase()
	{
		// Arrange
		var input = new DateTimeOffset(DateTime.Today.AddHours(14).AddMinutes(30).AddSeconds(45));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		// Time portion should be in lowercase (e.g., "pm" not "PM")
		var timePart = result[(result.IndexOf('@') + 1)..].Trim();
		Assert.AreEqual(timePart, timePart.ToLowerInvariant());
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_CoversTodayAndYesterday()
	{
		var today = DateTimeOffset.Now.Date.AddHours(10);
		var yesterday = DateTimeOffset.Now.Date.AddDays(-1).AddHours(10);
		var other = DateTimeOffset.Now.Date.AddDays(-3).AddHours(10);

		var strToday = today.ToFriendlyDateString();
		Assert.Contains("Today", strToday);

		var strYesterday = yesterday.ToFriendlyDateString();
		Assert.Contains("Yesterday", strYesterday);

		var strOther = other.ToFriendlyDateString();
		Assert.IsFalse(string.IsNullOrEmpty(strOther));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_EndOfDayToday_ReturnsToday()
	{
		// Arrange - End of today (23:59:59)
		var input = new DateTimeOffset(DateTime.Today.AddHours(23).AddMinutes(59).AddSeconds(59));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_ExactlyFiveDaysAgo_ReturnsDayName()
	{
		var input = new DateTimeOffset(DateTime.Today.AddDays(-5).AddHours(12));

		var result = input.ToFriendlyDateString();

		Assert.StartsWith(input.ToString("dddd", CultureInfo.CurrentCulture), result);
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_ExactlySixDaysAgo_ReturnsLongDate()
	{
		var input = new DateTimeOffset(DateTime.Today.AddDays(-6).AddHours(12));

		var result = input.ToFriendlyDateString();
		var expectedDate = input.ToString(CultureInfo.CurrentCulture.DateTimeFormat.LongDatePattern, CultureInfo.CurrentCulture);

		Assert.StartsWith(expectedDate, result);
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_FutureDate_ReturnsFormattedString()
	{
		// Arrange - Future date
		var input = new DateTimeOffset(DateTime.Today.AddDays(30).AddHours(9));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.Contains("@"));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_MidnightToday_ReturnsToday()
	{
		// Arrange - Midnight today
		var input = new DateTimeOffset(DateTime.Today);

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_OlderThanSixDays_ReturnsLongDate()
	{
		// Arrange - 10 days ago (outside the 6-day window)
		var input = new DateTimeOffset(DateTime.Today.AddDays(-10).AddHours(15).AddMinutes(45));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.Contains("@"));
		// Should be a full long date format, not a day name
		Assert.IsFalse(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
		Assert.IsFalse(result.StartsWith("Yesterday", StringComparison.OrdinalIgnoreCase));
	}
	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_Today_ReturnsToday()
	{
		// Arrange
		var input = new DateTimeOffset(DateTime.Today.AddHours(10).AddMinutes(30).AddSeconds(45));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
		Assert.IsTrue(result.Contains("@"));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_WithinLastSixDays_ReturnsDayName()
	{
		// Arrange - 3 days ago (within the 6-day window)
		var input = new DateTimeOffset(DateTime.Today.AddDays(-3).AddHours(10));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.Contains("@"));
		// Should contain a day name (Monday, Tuesday, etc.) not "Yesterday" or "TodayMidnight"
		Assert.IsFalse(result.StartsWith("Today", StringComparison.OrdinalIgnoreCase));
		Assert.IsFalse(result.StartsWith("Yesterday", StringComparison.OrdinalIgnoreCase));
	}

	[TestMethod]
	public void ToFriendlyDateString_DateTimeOffset_Yesterday_ReturnsYesterday()
	{
		// Arrange
		var input = new DateTimeOffset(DateTime.Today.AddDays(-1).AddHours(14).AddMinutes(30));

		// Act
		var result = input.ToFriendlyDateString();

		// Assert
		Assert.IsNotNull(result);
		Assert.IsTrue(result.StartsWith("Yesterday", StringComparison.OrdinalIgnoreCase));
		Assert.IsTrue(result.Contains("@"));
	}

	[TestMethod]
	public void ToFromMilliEpochTimeTest()
	{
		var currentTime = DateTime.Now;
		var epochTime = currentTime.ToMilliEpochTime();

		//PrintResult(epochTime, nameof(this.ToFromMilliEpochTimeTest));

		Assert.IsGreaterThan(0, epochTime);

		// Test reverse
		var convertedTime = epochTime.FromMilliEpochTime();

		Assert.IsTrue(convertedTime >= currentTime.Subtract(new TimeSpan(0, 5, 0)));

		//PrintResult(convertedTime, nameof(this.ToFromMilliEpochTimeTest));
	}

	[TestMethod]
	public void ToTimeOnly_ReturnsTimeComponent()
	{
		var value = new DateTime(2026, 7, 9, 13, 14, 15, 123, DateTimeKind.Utc);

		var result = value.ToTimeOnly();

		Assert.AreEqual(new TimeOnly(13, 14, 15, 123), result);
	}

	[TestMethod]
	public void TryParseInvariant_DateTimeSpan_Invalid_ReturnsFalse()
	{
		var input = "not-a-date".AsSpan();

		var success = input.TryParseInvariant(out DateTime value);

		Assert.IsFalse(success);
		Assert.AreEqual(default, value);
	}

	[TestMethod]
	public void TryParseInvariant_DateTimeSpan_Valid_ReturnsTrueAndValue()
	{
		var input = "2026-07-08T10:30:00".AsSpan();

		var success = input.TryParseInvariant(out DateTime value);

		Assert.IsTrue(success);
		Assert.AreEqual(2026, value.Year);
		Assert.AreEqual(7, value.Month);
		Assert.AreEqual(8, value.Day);
	}

}
