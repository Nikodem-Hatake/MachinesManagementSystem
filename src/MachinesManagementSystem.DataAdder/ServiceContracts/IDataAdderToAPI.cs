using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace MachinesManagementSystem.DataAdder.ServiceContracts;

public interface IDataAdderToAPI
{
    Task AddMachineChanges(object obj, BasicDeliverEventArgs eventArgs);
    Task AddMachineData(object obj, BasicDeliverEventArgs eventArgs);
    IChannel MachineChangesChannel { set; }
    IChannel MachineDatasChannel { set; }
}