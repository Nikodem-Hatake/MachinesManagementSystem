using ApexCharts;
using MachinesManagementSystem.Shared.DTO.AggregatedMachineDatas;
using MachinesManagementSystem.Shared.DTO.MachineDataValueTypeToCheck;
using MudBlazor;

namespace MachinesManagementSystem.WebApp.Client.Controls.Raports;

public partial class RaportForMachineChartComponent
{
    private AggregatedMachineDatasForMachineResponse _aggregatedMachineDatas = new()
    {
        AggregatedMachineDatasForDateTimes = []
    };
    private ApexChart<AggregatedMachineDataForDateTimeResponse> _chart;
    private ApexChartOptions<AggregatedMachineDataForDateTimeResponse> _chartOptions = new()
    {
        Chart = new()
        {
            Toolbar = new()
            {
                Tools = new()
                {
                    Download = false
                }
            }
        },
        Legend = new()
        {
            Labels = new()
            {
                Colors = new(Colors.DeepPurple.Lighten1)
            }
        },
        Title = new()
        {
            Style = new()
            {
                Color = Colors.DeepPurple.Lighten1
            },
            Text = "Raport"
        },
        Xaxis = new()
        {
            DecimalsInFloat = 2,
            Labels = new()
            {
                Style = new()
                {
                    Colors = new(Colors.DeepPurple.Lighten1)
                }
            },
        },
        Yaxis = new()
        {
            new()
            {
                DecimalsInFloat = 2,
                Labels = new()
                {
                    Style = new()
                    {
                        Colors = new(Colors.DeepPurple.Lighten1)
                    }
                }
            }
        }
    };
    private List<AggregatedMachineDataForDateTimeResponse> _filteredAggregatedMachineDatas = [];
    private MachineDataValueTypeToCheckResponse _machineDataValueToFilterBy = new();
    private string _machineName = string.Empty;

    public async Task FilterChartValues(MachineDataValueTypeToCheckResponse machineDataValueType)
    {
        _machineDataValueToFilterBy = machineDataValueType;
        _filteredAggregatedMachineDatas = _aggregatedMachineDatas.AggregatedMachineDatasForDateTimes
            .Where(x => x.AggregatedMachineDatas.Any(x => x.MachineValueTypeToCheckId
                == machineDataValueType.MachineDataValueTypeToCheckId))
            .ToList();
        _chartOptions.Title.Text = $"Raport for {_machineName} {_machineDataValueToFilterBy
            .MachineDataValueTypeToCheckName}";
        await InvokeAsync(StateHasChanged);
        await _chart.UpdateSeriesAsync();
        await _chart.UpdateOptionsAsync(false, true, false);
    }

    public async Task UpdateChartTitle(string machineName)
    {
        _machineName = machineName;
        _chartOptions.Title.Text = $"Raport for {_machineName} {_machineDataValueToFilterBy
            .MachineDataValueTypeToCheckName}";
        await _chart.UpdateOptionsAsync(false, true, false);
    }

    public async Task UpdateChartValues(AggregatedMachineDatasForMachineResponse aggregatedMachineDatas,
        string machineName)
    {
        _aggregatedMachineDatas = aggregatedMachineDatas;
        _machineName = machineName;
        _filteredAggregatedMachineDatas = [];
        _chartOptions.Title.Text = $"Raport for {_machineName}";
        await InvokeAsync(StateHasChanged);
        await _chart.UpdateSeriesAsync();
        await _chart.UpdateOptionsAsync(false, true, false);
    }
}