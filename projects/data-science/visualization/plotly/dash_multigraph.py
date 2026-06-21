import pandas as pd
import numpy as np
import dash
from dash import dcc
from dash import html
from dash.dependencies import Input, Output
import plotly.express as px
import os

dir = os.getcwd()
path = os.path.join(dir, 'C8. Visualization/M3. Dashboard/airline_data.csv')
airline_data = pd.read_csv(path)
# data = airline_data.sample(n=500, random_state=42)
# Create a dash application layout
app = dash.Dash(__name__)

app.layout = html.Div(children=[html.H1('Dash MultiGraph',style={'textAlign': 'center', 'color': '#503D36', 'font-size': 40}),
                                html.Div(["Input Year: ",
                                          dcc.Input(id='input-year', value='2010', type='number', style={'height':'50px', 'font-size': 35})],
                                          style={'font-size': 40}),
                                html.Br(),
                                html.Br(),
                                html.Div([
                                    html.Div(dcc.Graph(id='carrier-plot')),
                                    html.Div(dcc.Graph(id='weather-plot'))],
                                    style={'display': 'flex'}),
                                
                                html.Div([
                                    html.Div(dcc.Graph(id='nas-plot')),
                                    html.Div(dcc.Graph(id='security-plot'))],
                                    style={'display': 'flex', 'flexDirection': 'row'}),
                                
                                html.Div(dcc.Graph(id='late-plot'))

                                ])


@app.callback(
    [Output(component_id='carrier-plot', component_property='figure'),
     Output(component_id='weather-plot', component_property='figure'),
     Output(component_id='nas-plot', component_property='figure'),
     Output(component_id='security-plot', component_property='figure'),
     Output(component_id='late-plot', component_property='figure')],
     Input(component_id='input-year', component_property='value')
)
#CarrierDelay,WeatherDelay,NASDelay,SecurityDelay,LateAircraftDelay
def draw(input):

    dir = os.getcwd()
    path = os.path.join(dir, 'C8. Visualization/M3. Dashboard/airline_data.csv')
    airline_data = pd.read_csv(path)

    data_filtered = airline_data[airline_data['Year']== int(input)]

    carrier_data = data_filtered.groupby(['Month', 'Reporting_Airline'])['CarrierDelay'].mean().reset_index()
    carrrier_fig = px.line(data_frame=carrier_data, x='Month', y='CarrierDelay', color= 'Reporting_Airline', title='CarrierDelay')

    weather_data = data_filtered.groupby(['Month', 'Reporting_Airline'])['WeatherDelay'].mean().reset_index()
    weather_fig = px.line(data_frame=weather_data, x='Month', y='WeatherDelay', color= 'Reporting_Airline', title='WeatherDelay')

    nas_data = data_filtered.groupby(['Month', 'Reporting_Airline'])['NASDelay'].mean().reset_index()
    nas_fig = px.line(data_frame=nas_data, x='Month', y='NASDelay', color= 'Reporting_Airline', title='NASDelay')

    security_data = data_filtered.groupby(['Month', 'Reporting_Airline'])['SecurityDelay'].mean().reset_index()
    security_fig = px.line(data_frame=security_data, x='Month', y='SecurityDelay', color= 'Reporting_Airline', title='SecurityDelay')

    late_data = data_filtered.groupby(['Month', 'Reporting_Airline'])['LateAircraftDelay'].mean().reset_index()
    late_fig = px.line(data_frame=late_data, x='Month', y='LateAircraftDelay', color= 'Reporting_Airline', title='LateAircraftDelay')

    return [carrrier_fig, weather_fig, nas_fig, security_fig, late_fig]

# Build dash app layout
# app.layout = html.Div(children=[ html.H1('Flight Delay Time Statistics', 
#                                 style={'textAlign': 'center', 'color': '#503D36',
#                                 'font-size': 30}),
#                                 html.Div(["Input Year: ", dcc.Input(id='input-year', value='2010', 
#                                 type='number', style={'height':'35px', 'font-size': 30}),], 
#                                 style={'font-size': 30}),
#                                 html.Br(),
#                                 html.Br(), 
#                                 # Segment 1
#                                 html.Div([
#                                         html.Div(dcc.Graph(id='carrier-plot')),
#                                         html.Div(dcc.Graph(id='weather-plot'))
#                                 ], style={'display': 'flex'}),
#                                 # Segment 2
#                                 html.Div([
#                                         html.Div(dcc.Graph(id='nas-plot')),
#                                         html.Div(dcc.Graph(id='security-plot'))
#                                 ], style={'display': 'flex'}),
#                                 # Segment 3
#                                 html.Div(dcc.Graph(id='late-plot'))
#                                 ])

# """ Compute_info function description

# This function takes in airline data and selected year as an input and performs computation for creating charts and plots.

# Arguments:
#     airline_data: Input airline data.
#     entered_year: Input year for which computation needs to be performed.
    
# Returns:
#     Computed average dataframes for carrier delay, weather delay, NAS delay, security delay, and late aircraft delay.

# """
# def compute_info(airline_data, entered_year):
#     # Select data
#     df =  airline_data[airline_data['Year']==int(entered_year)]
#     # Compute delay averages
#     avg_car = df.groupby(['Month','Reporting_Airline'])['CarrierDelay'].mean().reset_index()
#     avg_weather = df.groupby(['Month','Reporting_Airline'])['WeatherDelay'].mean().reset_index()
#     avg_NAS = df.groupby(['Month','Reporting_Airline'])['NASDelay'].mean().reset_index()
#     avg_sec = df.groupby(['Month','Reporting_Airline'])['SecurityDelay'].mean().reset_index()
#     avg_late = df.groupby(['Month','Reporting_Airline'])['LateAircraftDelay'].mean().reset_index()
#     return avg_car, avg_weather, avg_NAS, avg_sec, avg_late

# """Callback Function

# Function that returns fugures using the provided input year.

# Arguments:

#     entered_year: Input year provided by the user.
    
# Returns:

#     List of figures computed using the provided helper function `compute_info`.
# """
# # Callback decorator
# @app.callback( [
#                Output(component_id='carrier-plot', component_property='figure'),
#                Output(component_id='weather-plot', component_property='figure'),
#                Output(component_id='nas-plot', component_property='figure'),
#                Output(component_id='security-plot', component_property='figure'),
#                Output(component_id='late-plot', component_property='figure')
#                ],
#                Input(component_id='input-year', component_property='value'))
# # Computation to callback function and return graph
# def get_graph(entered_year):
    
#     # Compute required information for creating graph from the data
#     avg_car, avg_weather, avg_NAS, avg_sec, avg_late = compute_info(airline_data, entered_year)
            
#     # Line plot for carrier delay
#     carrier_fig = px.line(avg_car, x='Month', y='CarrierDelay', color='Reporting_Airline', title='Average carrrier delay time (minutes) by airline')
#     # Line plot for weather delay
#     weather_fig = px.line(avg_weather, x='Month', y='WeatherDelay', color='Reporting_Airline', title='Average weather delay time (minutes) by airline')
#     # Line plot for nas delay
#     nas_fig = px.line(avg_NAS, x='Month', y='NASDelay', color='Reporting_Airline', title='Average NAS delay time (minutes) by airline')
#     # Line plot for security delay
#     sec_fig = px.line(avg_sec, x='Month', y='SecurityDelay', color='Reporting_Airline', title='Average security delay time (minutes) by airline')
#     # Line plot for late aircraft delay
#     late_fig = px.line(avg_late, x='Month', y='LateAircraftDelay', color='Reporting_Airline', title='Average late aircraft delay time (minutes) by airline')
            
#     return[carrier_fig, weather_fig, nas_fig, sec_fig, late_fig]

# Run the app
if __name__ == '__main__':
    app.run(host='0.0.0.0', port='8050')