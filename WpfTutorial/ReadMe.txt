Triggers are powerful features used in XAML to change the appearance or behavior of UI elements automatically 
based on certain conditions (such as property values, events, or data changes). 
They are commonly used in Styles, ControlTemplates, and DataTemplates without needing code-behind.

Types of Triggers in WPF
--------------------------------------------------------------------------------------------------------------
1. Property Trigger
--------------------
Changes UI when a dependency property value meets a condition.

Example: change button background on mouse hover

<Button Content="Hover Me" Width="150" Height="40">
    <Button.Style>
        <Style TargetType="Button">
            <Setter Property="Background" Value="LightBlue"/>
            <Style.Triggers>
                <Trigger Property="IsMouseOver" Value="True">
                    <Setter Property="Background" Value="Orange"/>
                </Trigger>
            </Style.Triggers>
        </Style>
    </Button.Style>
</Button>


2. Data Trigger
________________

Works when a binding data value meets a condition.

<TextBlock Text="Status" FontSize="20">
    <TextBlock.Style>
        <Style TargetType="TextBlock">
            <Style.Triggers>
                <DataTrigger Binding="{Binding IsActive}" Value="True">
                    <Setter Property="Foreground" Value="Green"/>
                </DataTrigger>
                <DataTrigger Binding="{Binding IsActive}" Value="False">
                    <Setter Property="Foreground" Value="Red"/>
                </DataTrigger>
            </Style.Triggers>
        </Style>
    </TextBlock.Style>
</TextBlock>


3. MultiTrigger
_______________
Multiple property conditions must be true.

<Style TargetType="Button">
    <Setter Property="Foreground" Value="Black"/>
    <Style.Triggers>
        <MultiTrigger>
            <MultiTrigger.Conditions>
                <Condition Property="IsMouseOver" Value="True"/>
                <Condition Property="IsEnabled" Value="True"/>
            </MultiTrigger.Conditions>
            <Setter Property="Foreground" Value="White"/>
            <Setter Property="Background" Value="DarkBlue"/>
        </MultiTrigger>
    </Style.Triggers>
</Style>

4. MultiDataTrigger
___________________
Multiple data-based conditions.


5. Event Trigger
________________
Runs actions when an event occurs (mostly used for animations).

<Button Content="Animate">
    <Button.Triggers>
        <EventTrigger RoutedEvent="Button.Click">
            <BeginStoryboard>
                <Storyboard>
                    <DoubleAnimation Storyboard.TargetProperty="Width" To="300" Duration="0:0:1"/>
                </Storyboard>
            </BeginStoryboard>
        </EventTrigger>
    </Button.Triggers>
</Button>



Where triggers are used?
------------------------

| Used in                  | Works For                       |
| ------------------------ | ------------------------------- |
| Style                    | Applying triggers on controls   |
| ControlTemplate          | Change look of control template |
| DataTemplate             | UI changes based on data        |
| Storyboard/Animation     | Event Triggers                  |




| Trigger Type     | Condition based on           | Use case                  |
| ---------------- | ---------------------------- | ------------------------- |
| **Trigger**      | Property value               | UI state changes          |
| **DataTrigger**  | Data binding                 | MVVM scenario             |
| **MultiTrigger** | Multiple property conditions | Combine UI states         |
| **EventTrigger** | UI event occurs              | Animations, click effects |
