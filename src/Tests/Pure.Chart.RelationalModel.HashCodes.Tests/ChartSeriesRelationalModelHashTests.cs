using System.Collections;
using Pure.Chart.RelationalModel.Abstractions;
using Pure.Chart.RelationalModel.HashCodes.Tests.Doubles;
using Pure.HashCodes;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Chart.RelationalModel.HashCodes.Tests;

public sealed record ChartSeriesRelationalModelHashTests
{
    private readonly byte[] _typePrefix =
    [
        243,
        25,
        157,
        1,
        93,
        28,
        13,
        115,
        186,
        164,
        140,
        177,
        255,
        182,
        231,
        87,
    ];

    [Fact]
    public void ProduceCorrectHashFromModel()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(model);

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromValues()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashYAxisSourceHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashYAxisSourceHashLineTypeHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            color
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashYAxisSourceHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            lineType,
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashXAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            yAxisSource,
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashLegendHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            xAxisSource,
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashChartIdHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            legend,
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLegendHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLegendHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            chartId,
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromChartIdHashLegendHashXAxisSourceHashYAxisSourceHashLineTypeHashColorHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            id,
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromHashes()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        ChartSeriesRelationalModelHash expected = new ChartSeriesRelationalModelHash(
            model
        );
        ChartSeriesRelationalModelHash actual = new ChartSeriesRelationalModelHash(
            new DeterminedHash(id),
            new DeterminedHash(chartId),
            new DeterminedHash(legend),
            new DeterminedHash(xAxisSource),
            new DeterminedHash(yAxisSource),
            new DeterminedHash(lineType),
            new DeterminedHash(color)
        );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        IEnumerable hashEnumerable = new ChartSeriesRelationalModelHash(model);

        IEnumerator<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(chartId))
                .Concat(new DeterminedHash(legend))
                .Concat(new DeterminedHash(xAxisSource))
                .Concat(new DeterminedHash(yAxisSource))
                .Concat(new DeterminedHash(lineType))
                .Concat(new DeterminedHash(color))
        ).GetEnumerator();

        bool equal = true;

        foreach (object item in hashEnumerable)
        {
            _ = expectedHash.MoveNext();
            if ((byte)item != expectedHash.Current)
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProducesCorrectHash()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel model = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        );

        IEnumerable<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(chartId))
                .Concat(new DeterminedHash(legend))
                .Concat(new DeterminedHash(xAxisSource))
                .Concat(new DeterminedHash(yAxisSource))
                .Concat(new DeterminedHash(lineType))
                .Concat(new DeterminedHash(color))
        );

        Assert.Equal(expectedHash, new ChartSeriesRelationalModelHash(model));
    }

    [Fact]
    public void ProduceDifferentHashesForDifferentLineTypes()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString color = new RandomString();

        IChartSeriesRelationalModel solid = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new String("solid"),
            color
        );

        IChartSeriesRelationalModel dashed = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            new String("dashed"),
            color
        );

        Assert.False(
            new ChartSeriesRelationalModelHash(solid).SequenceEqual(
                new ChartSeriesRelationalModelHash(dashed)
            )
        );
    }

    [Fact]
    public void ProduceDifferentHashesForDifferentColors()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();

        IChartSeriesRelationalModel red = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new String("#FF0000")
        );

        IChartSeriesRelationalModel blue = new FakeChartSeriesRelationalModel(
            id,
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            new String("#0000FF")
        );

        Assert.False(
            new ChartSeriesRelationalModelHash(red).SequenceEqual(
                new ChartSeriesRelationalModelHash(blue)
            )
        );
    }

    [Fact]
    public void ProduceDifferentHashesForDifferentColorHashes()
    {
        IGuid id = new Guid();
        IGuid chartId = new Guid();
        IString legend = new RandomString();
        IString xAxisSource = new RandomString();
        IString yAxisSource = new RandomString();
        IString lineType = new RandomString();

        Assert.False(
            new ChartSeriesRelationalModelHash(
                id,
                chartId,
                legend,
                xAxisSource,
                yAxisSource,
                lineType,
                new DeterminedHash(new String("#FF0000"))
            ).SequenceEqual(
                new ChartSeriesRelationalModelHash(
                    id,
                    chartId,
                    legend,
                    xAxisSource,
                    yAxisSource,
                    lineType,
                    new DeterminedHash(new String("#0000FF"))
                )
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ChartSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).Equals(
                new ChartSeriesRelationalModelHash(
                    new Guid(),
                    new Guid(),
                    new RandomString(),
                    new RandomString(),
                    new RandomString(),
                    new RandomString(),
                    new RandomString()
                )
            )
        );
    }

    [Fact]
    public void ThrowExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ChartSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).Equals(new object())
        );
    }

    [Fact]
    public void ThrowExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ChartSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).GetHashCode()
        );
    }

    [Fact]
    public void ThrowExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new ChartSeriesRelationalModelHash(
                new Guid(),
                new Guid(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString(),
                new RandomString()
            ).ToString()
        );
    }
}
