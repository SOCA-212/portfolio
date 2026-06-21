import pandas as pd
import numpy as np
import dash
from dash import html, dcc
from dash.dependencies import Input, Output
import plotly.graph_objects as go
import plotly.express as px

URL = "https://cf-courses-data.s3.us.cloud-object-storage.appdomain.cloud/IBMDeveloperSkillsNetwork-DV0101EN-SkillsNetwork/Data%20Files/historical_automobile_sales.csv"
data = pd.read_csv(URL)

year_list = list(data.Year.unique())
month_order = ["Jan", "Feb", "Mar", "Apr", "May", "Jun",
               "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"]

data['Month'] = pd.Categorical(data['Month'], categories=month_order, ordered=True)

app = dash.Dash(__name__)

app.layout = html.Div(
    [
        html.H1('Automobile Sales Statistics Dashboard', style={'textAlign': 'center', 'color': '503D36', 'font-size': 26}),
        html.Div(
            [
                html.H2('Select Report-type:'),
                dcc.Dropdown(
                    id='dropdown-statistics',
                    options=[{'label': 'Yearly Statistics', 'value': 'Yearly Statistics'},
                            {'label': 'Recession Period Statistics', 'value': 'Recession Period Statistics'}],
                    placeholder='Select a report type',
                    style={'value': 'Select Statistics'}
                            ),
                html.H2('Select Year'),
                dcc.Dropdown(
                    id='select-year',
                    options=[{'label': i, 'value': i} for i in year_list],
                    placeholder='Select-year',
                    value='Select-year')
            ]),
        html.Div(
            [
                html.Div(id='output-container', className='chart-grid')

            ])
    
    ])

@app.callback(
        Output(component_id='select-year', component_property='disabled'),
        Input(component_id='dropdown-statistics', component_property='value')
)
def update_input_container(mode):
    if mode == 'Yearly Statistics':
        return False
    else:
        return True
    
@app.callback(
    Output(component_id='output-container', component_property='children'),
    [
        Input(component_id='dropdown-statistics', component_property='value'),
        Input(component_id='select-year', component_property='value')
    ]
)
def update_output_container(mode, year):
    if mode == 'Recession Period Statistics':
        recession_data = data[data['Recession']==1]

        #Plot 1 Automobile sales fluctuate over Recession Period (year wise) using line chart
        df1 = recession_data.groupby('Year')['Automobile_Sales'].mean().reset_index()
        fig1 = px.line(data_frame=df1, x='Year', y='Automobile_Sales', labels={'Automobile_Sales': 'Sales'}, title='<b>Automobile sales</b>')
        chart1 = dcc.Graph(figure=fig1)

        #Plot 2 Calculate the average number of vehicles sold by vehicle type and represent as a Bar chart
        df2 = recession_data.groupby('Vehicle_Type')['Automobile_Sales'].mean().reset_index()
        fig2 = px.bar(data_frame=df2, x='Vehicle_Type', y='Automobile_Sales', labels={'Vehicle_Type': 'Vehicle Type', 'Automobile_Sales': 'Sales'}, title='<b>Vehicles Sold</b>')

        chart2 = dcc.Graph(figure=fig2)
        # Plot 3 : Pie chart for total expenditure share by vehicle type during recessions
        df3 = recession_data.groupby('Vehicle_Type')['Advertising_Expenditure'].sum().reset_index()
        fig3 = px.pie(data_frame=df3, values='Advertising_Expenditure', names='Vehicle_Type', 
                      labels={'Vehicle_Type': 'Vehicle Type', 'Advertising_Expenditure': 'Advertising Expenditure'}, title='<b>Advertising Expenditure</b>')
        fig3.update_layout(legend_title_text='Vehicle Type')
        chart3 = dcc.Graph(figure=fig3)

        # Plot 4 Develop a Bar chart for the effect of unemployment rate on vehicle type and sales
        df4 = recession_data.groupby(['unemployment_rate', 'Vehicle_Type'])['Automobile_Sales'].mean().reset_index()
        fig4 = px.bar(data_frame=df4, x='unemployment_rate', y='Automobile_Sales', color='Vehicle_Type',
                      labels={'unemployment_rate': 'Unemployment Rate', 'Automobile_Sales': 'Sales', 'Vehicle_Type': 'Vehicle Type'}, title='<b>Effect of Unemployment Rate on Vehicle Type and Sales</b>')
        chart4 = dcc.Graph(figure=fig4)

        return[
            html.Div([
                chart1, chart2],
                style={'display': 'flex'}
                ),
            html.Div([
                chart3, chart4],
                style={'display': 'flex'}
                )
        ]
    
    elif year and mode == 'Yearly Statistics':
        year_data = data[data['Year'] == int(year)]

        # Plot 1 :Yearly Automobile sales using line chart for the whole period.
        df1 = data.groupby('Year')['Automobile_Sales'].mean().reset_index()
        fig1 = px.line(data_frame=df1, x='Year', y='Automobile_Sales',
                       labels={'Automobile_Sales': 'Sales'}, title='<b>Yearly Automobile sales</b>')
        chart1 = dcc.Graph(figure=fig1)

        # Plot 2 :Total Monthly Automobile sales using line chart.
        df2 = data.groupby('Month')['Automobile_Sales'].mean().reset_index()
        fig2 = px.line(data_frame=df2, x='Month', y='Automobile_Sales', category_orders={'Month': month_order},
                       labels={'Automobile_Sales': 'Sales'}, title='<b>Monthly Automobile sales</b>')
        chart2 = dcc.Graph(figure=fig2)

        # Plot 3 :Plot bar chart for average number of vehicles sold during the given year
        df3 = year_data.groupby('Vehicle_Type')['Automobile_Sales'].mean().reset_index()
        fig3 = px.bar(data_frame=df3, x='Vehicle_Type', y='Automobile_Sales',
                       labels={'Vehicle_Type': 'Vehicle Type', 'Automobile_Sales': 'Sales'}, title='<b>Vehicles Sold</b>')
        chart3 = dcc.Graph(figure=fig3)

        # Plot 4 Total Advertisement Expenditure for each vehicle using pie chart
        df4 = year_data.groupby('Vehicle_Type')['Advertising_Expenditure'].mean().reset_index()
        fig4 = px.pie(data_frame=df4, values='Advertising_Expenditure', names='Vehicle_Type',
                       labels={'Vehicle_Type': 'Vehicle Type', 'Advertising_Expenditure': 'Advertising Expenditure'}, title='<b>Advertisement Expenditure</b>')
        fig4.update_layout(legend_title_text='Vehicle Type')
        chart4 = dcc.Graph(figure=fig4)

        return[
            html.Div([
                chart1, chart2],
                style={'display': 'flex'}
                ),
            html.Div([
                chart3, chart4],
                style={'display': 'flex'}
                )
        ]

if __name__ == '__main__':
    app.run(host='0.0.0.0', port=8050)