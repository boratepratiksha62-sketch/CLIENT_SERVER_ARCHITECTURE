
import React, { useState, useEffect } from 'react'; // This are two react hooks called React Hooks useState and useEffect

const Hero = () => {

  // 1. Creating state variables

  const [leftData, setLeftData] = useState(null);
  const [rightData, setRightData] = useState(null);


  // 2. Fetching data using async/await

  const fetchData = async () => {

    const response = await fetch(
      'https://jsonplaceholder.typicode.com/users'
    );

    const data = await response.json();

    setLeftData(data[0]);
    setRightData(data[1]);

  };


  // 3. Calling API when component loads

  useEffect(() => {
    fetchData();
  }, []);


  // 4. Return JSXx

  return (

    <div className='flex justify-between ml-20 mr-20 mt-20'>

      {/* LEFT CONTAINER */}

      <div className='w-1/2'>
        <h1 className='text-3xl font-bold mb-5'>
          Left Container
        </h1>

        {leftData ? (
          <div>
            <h2 className='text-xl font-bold'>
              {leftData.name} 
            </h2>

            <p>{leftData.email}</p>
            <p>{leftData.phone}</p>
            <p>{leftData.website}</p>
          </div>
        ) : (
          <p>Loading left data...</p>
        )}

      </div>


      {/* RIGHT CONTAINER */}

      <div className='w-1/2'>
        <h1 className='text-3xl font-bold mb-5'>
          Right Container
        </h1>

        {rightData ? (
          <div>
            <h2 className='text-xl font-bold'>
              {rightData.name}
            </h2>

            <p>{rightData.email}</p>
            <p>{rightData.phone}</p>
            <p>{rightData.website}</p>
          </div>
        ) : (
          <p>Loading right data...</p>
        )}

      </div>

    </div>

  );
};

export default Hero;
