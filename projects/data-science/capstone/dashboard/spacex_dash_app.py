# Import required libraries
import pandas as pd
import dash
from dash import html
from dash import dcc
from dash.dependencies import Input, Output
import plotly.express as px
import os

# Read the airline data into pandas dataframe
spacex_df = pd.read_csv(r"C:\Users\ChuVP\OneDrive\Documents\GitHub\IBMDS\C10. Capstone\M3. Dashboard\Dashboard\spacex_launch_dash.csv")
max_payload = spacex_df['Payload Mass (kg)'].max()
min_payload = spacex_df['Payload Mass (kg)'].min()

# Create a dash application
app = dash.Dash(__name__)

# Create an app layout
app.layout = html.Div(children=[html.H1('SpaceX Launch Records Dashboard',
                                        style={'textAlign': 'center', 'color': '#503D36',
                                               'font-size': 40}),
                                # TASK 1: Add a dropdown list to enable Launch Site selection
                                # The default select value is for ALL sites
                                dcc.Dropdown(id='site-dropdown', options = spacex_df['Launch Site'].unique(), value = spacex_df['Launch Site'].unique(), multi = True),
                                html.Br(),

                                # TASK 2: Add a pie chart to show the total successful launches count for all sites
                                # If a specific launch site was selected, show the Success vs. Failed counts for the site
                                html.Div(dcc.Graph(id='success-pie-chart')),
                                html.Br(),

                                html.P("Payload range (Kg):"),
                                # TASK 3: Add a slider to select payload range
                                dcc.RangeSlider(id='payload-slider', max = 10000, min = min_payload, step = 1000, value=[0, 10000]),

                                # TASK 4: Add a scatter chart to show the correlation between payload and launch success
                                # html.Div(dcc.Graph(id='success-payload-scatter-chart')),
                                html.Div(dcc.Graph(id= 'success-payload-scatter-chart'))
                                ])

# TASK 2:
# Add a callback function for `site-dropdown` as input, `success-pie-chart` as output
@app.callback(
    Output(component_id='success-pie-chart', component_property='figure'),
    Input(component_id='site-dropdown', component_property='value')
)
def task2(sites):
    mask = spacex_df['Launch Site'].isin(sites) & spacex_df['class'] == 1
    if len(sites) > 1:
        mask = spacex_df['Launch Site'].isin(sites) & spacex_df['class'] == 1
        task2_df = spacex_df[mask].groupby('Launch Site')['class'].count().reset_index()
        task2_df.rename(columns={'class': 'Success'}, inplace=True)
        pie = px.pie(data_frame=task2_df, names=task2_df['Launch Site'], values=task2_df['Success'])
    elif len(sites) == 1:
        mask = spacex_df['Launch Site'].isin(sites)
        task2_df = spacex_df[mask]['class'].value_counts().reset_index()
        task2_df['class'] = task2_df['class'].apply(lambda x: 'Success' if x == 1 else 'Fail')
        order = ['Success', 'Fail']
        task2_df['class'] = pd.Categorical(task2_df['class'], categories = order, ordered=True)
        pie = px.pie(data_frame=task2_df, names = 'class', values = 'count', category_orders = {'class': order})
    elif len(sites) == 0:
        pie = None
    return pie

# TASK 4:
# Add a callback function for `site-dropdown` and `payload-slider` as inputs, `success-payload-scatter-chart` as output
@app.callback(
    Output(component_id='success-payload-scatter-chart', component_property='figure'),
    [Input(component_id='site-dropdown', component_property='value'),
     Input(component_id='payload-slider', component_property='value')]
)
def task4(sites, payload):
    # mask = spacex_df['Launch Site'].isin(sites) & spacex_df['class'] == 1 & (spacex_df['Payload Mass (kg)'] <= payload[1]) & (spacex_df['Payload Mass (kg)'] >= payload[0])
    # task4_df = spacex_df[mask].groupby('Launch Site')['class'].count().reset_index()
    # task4_df.rename(columns={'class': 'Success'}, inplace=True)
    # chart = px.bar(data_frame=task4_df, x='Launch Site', y='Success')
    mask = spacex_df['Launch Site'].isin(sites) & (spacex_df['Payload Mass (kg)'] <= payload[1]) & (spacex_df['Payload Mass (kg)'] >= payload[0])
    task4_df = spacex_df[mask]
    chart = px.scatter(data_frame=task4_df, x='Payload Mass (kg)', y='class', color='Launch Site')
    return chart

# Run the app
if __name__ == '__main__':
    app.run()