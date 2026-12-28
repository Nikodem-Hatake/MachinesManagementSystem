using AutoFixture;
using FluentAssertions;
using MachinesManagementSystem.Core.ServiceContracts;
using MachinesManagementSystem.Core.Services;
using MachinesManagementSystem.Domain.Entities;
using MachinesManagementSystem.Domain.RepositoryContracts;
using MachinesManagementSystem.Shared.DTO.MachineDatas;
using Microsoft.Extensions.Logging;
using Moq;

namespace MachinesManagementSystem.ServiceTests;

public class MachineDatasServiceTest
{
    private Fixture _fixture = new();
    private Mock<IMachineDatasRepository> _machineDatasRepositoryMock = new();
    private IMachineDatasService _machineDatasService;

    public MachineDatasServiceTest()
    {
        _machineDatasService = new MachineDatasService(_machineDatasRepositoryMock.Object,
            new Mock<ILogger<MachineDatasService>>().Object);
    }

    #region AddMachineData

    [Fact]
    public async Task AddMachineDataShouldReturnTrueWhenMachineDataIsAddedInRepository()
    {
        var request = _fixture.Create<MachineDataAddRequest>();
        _machineDatasRepositoryMock.Setup(x => x.AddMachineData(It.IsAny<MachineData>()))
            .ReturnsAsync(true);

        var result = await _machineDatasService.AddMachineData(request);

        result.Should().BeTrue();
    }

    [Fact]
    public async Task AddMachineDataShouldReturnFalseWhenMachineDataIsNotAddedInRepository()
    {
        var request = _fixture.Create<MachineDataAddRequest>();
        _machineDatasRepositoryMock.Setup(x => x.AddMachineData(It.IsAny<MachineData>()))
            .ReturnsAsync(false);

        var result = await _machineDatasService.AddMachineData(request);

        result.Should().BeFalse();
    }

    #endregion
}