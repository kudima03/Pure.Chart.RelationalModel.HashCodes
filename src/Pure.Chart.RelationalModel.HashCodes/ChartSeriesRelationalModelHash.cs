using System.Collections;
using Pure.Chart.RelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Chart.RelationalModel.HashCodes;

public sealed record ChartSeriesRelationalModelHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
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

    private readonly IDeterminedHash _idHash;

    private readonly IDeterminedHash _chartIdHash;

    private readonly IDeterminedHash _legendHash;

    private readonly IDeterminedHash _xAxisSourceHash;

    private readonly IDeterminedHash _yAxisSourceHash;

    private readonly IDeterminedHash _lineTypeHash;

    private readonly IDeterminedHash _colorHash;

    public ChartSeriesRelationalModelHash(IChartSeriesRelationalModel model)
        : this(
            model.Id,
            model.ChartId,
            model.Legend,
            model.XAxisSource,
            model.YAxisSource,
            model.LineType,
            model.Color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            new DeterminedHash(yAxisSource),
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            new DeterminedHash(lineType),
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            new DeterminedHash(yAxisSource),
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            color
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IString color
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            new DeterminedHash(color)
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            new DeterminedHash(yAxisSource),
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSourceHash,
            lineType,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IString lineType,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            new DeterminedHash(lineType),
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartId,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSource,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSource,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legend,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IGuid chartId,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            new DeterminedHash(chartId),
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IString yAxisSource,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            new DeterminedHash(yAxisSource),
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IString xAxisSource,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            legendHash,
            new DeterminedHash(xAxisSource),
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IGuid id,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            new DeterminedHash(id),
            chartIdHash,
            legendHash,
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IString legend,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
        : this(
            idHash,
            chartIdHash,
            new DeterminedHash(legend),
            xAxisSourceHash,
            yAxisSourceHash,
            lineTypeHash,
            colorHash
        )
    { }

    public ChartSeriesRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash chartIdHash,
        IDeterminedHash legendHash,
        IDeterminedHash xAxisSourceHash,
        IDeterminedHash yAxisSourceHash,
        IDeterminedHash lineTypeHash,
        IDeterminedHash colorHash
    )
    {
        _idHash = idHash;
        _chartIdHash = chartIdHash;
        _legendHash = legendHash;
        _xAxisSourceHash = xAxisSourceHash;
        _yAxisSourceHash = yAxisSourceHash;
        _lineTypeHash = lineTypeHash;
        _colorHash = colorHash;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new DeterminedHash(
            TypePrefix
                .Concat(_idHash)
                .Concat(_chartIdHash)
                .Concat(_legendHash)
                .Concat(_xAxisSourceHash)
                .Concat(_yAxisSourceHash)
                .Concat(_lineTypeHash)
                .Concat(_colorHash)
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public bool Equals(ChartSeriesRelationalModelHash? other)
    {
        throw new NotSupportedException();
    }

    public override int GetHashCode()
    {
        throw new NotSupportedException();
    }

    public override string ToString()
    {
        throw new NotSupportedException();
    }
}
