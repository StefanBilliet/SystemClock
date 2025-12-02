using System;
using System.Threading.Tasks;
using Xunit;

namespace SystemClock.Tests;

public class SystemClockTests
{
    private readonly SystemClockTester _sut;

    public SystemClockTests()
    {
        Clock.Reset();
        _sut = new SystemClockTester();
    }
        
    [Fact]
    public void WHEN_Set_THEN_Now_is_fixed()
    {
        var now = new DateTimeOffset(2021,1,1, 0,0,0, TimeSpan.Zero);
        Clock.Set(now);
            
        Assert.Equal(now, _sut.Now());
    }
        
    [Fact]
    public async Task WHEN_Set_THEN_NowAsync_is_fixed()
    {
        var now = new DateTimeOffset(2021,1,2,0,0,0, TimeSpan.Zero);
        Clock.Set(now);
            
        Assert.Equal(now, await _sut.NowAsync());
    }
        
    [Fact]
    public void WHEN_Reset_THEN_Now_is_not_fixed()
    {
        var fixedValue = new DateTimeOffset(2021,1,2,0,0,0, TimeSpan.Zero);
        Clock.Set(fixedValue);
        Clock.Reset();

        var now = _sut.Now();
        var newNow = _sut.Now();
            
        Assert.NotEqual(now, newNow);
        Assert.NotEqual(fixedValue, now);
        Assert.NotEqual(fixedValue, newNow);
    }
        
    [Fact]
    public async Task WHEN_Reset_THEN_NowAsync_is_not_fixed()
    {
        var fixedValue = new DateTimeOffset(2021,1,2,0,0,0, TimeSpan.Zero);
        Clock.Set(fixedValue);
        Clock.Reset();

        var now = await _sut.NowAsync();
        var newNow = await _sut.NowAsync();
            
        Assert.NotEqual(now, newNow);
        Assert.NotEqual(fixedValue, now);
        Assert.NotEqual(fixedValue, newNow);
    }
    
    [Fact]
    public void WHEN_Set_local_time_THEN_UtcNow_converts_from_local()
    {
        var localTime = new DateTimeOffset(2021, 1, 1, 12, 0, 0, TimeSpan.FromHours(+2));
        Clock.Set(localTime);

        var utc = Clock.UtcNow;

        Assert.Equal(localTime.ToUniversalTime(), utc);
    }
}