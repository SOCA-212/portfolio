import pandas as pd
import plotly.graph_objects as go
import plotly.express as px
import dash
from dash import dcc
from dash import html
from dash.dependencies import Input, Output
import os

dir = os.getcwd()
path = os.path.join(dir, 'C8. Visualization/M3. Dashboard/airline_data.csv')
airline_data = pd.read_csv(path)
data = airline_data.sample(n=500, random_state=42)

# Create a dash application layout
app = dash.Dash(__name__)

# Get the layout of the application and adjust it.
# Create an outer division using html.Div and add title to the dashboard using html.H1 component
# Add a html.Div and core input text component
# Finally, add graph component.
app.layout = html.Div(children=[html.H1('Airline Performance Dashboard',style={'textAlign': 'center', 'color': '#503D36', 'font-size': 40}),
                                html.Div(["Input Year: ", dcc.Input(id='input-year', value='2010', 
                                            type='number', style={'height':'50px', 'font-size': 35}),], 
                                            style={'font-size': 40}),
                                html.Br(),
                                html.Br(),
                                html.Div(id='output2'),
                                html.Br(),
                                html.Br(),
                                html.Div(dcc.Graph(id='bar-plot'))
                                ])
# add callback decorator
@app.callback( Output(component_id='bar-plot', component_property='figure'),
               Input(component_id='input-year', component_property='value'))
# Add computation to callback function and return graph
def get_graph(entered_year):
    # Select 2019 data
    df =  airline_data[airline_data['Year']==int(entered_year)]
    
    # Group the data by Month and compute average over arrival delay time.
    bar_data = df.groupby('DestState')['Flights'].sum().reset_index()
    fig = px.bar(data_frame=bar_data, x='DestState', y='Flights', title='Flights to Destination State')
    return fig

@app.callback(Output(component_id='output2', component_property='children'),
              Input(component_id='input-year', component_property='value'))
def output2(enter_year):
    return f'You entered {enter_year}'

if __name__ == '__main__':
    app.run(host='0.0.0.0', port='8050')