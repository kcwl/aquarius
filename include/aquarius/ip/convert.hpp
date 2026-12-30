#pragma once
#include <aquarius/detail/asio.hpp>

namespace aquarius
{
	inline std::string v4_to_string(uint32_t ip_addr)
	{
		asio::ip::address_v4 v4(ip_addr);

		return v4.to_string();
	}

	inline uint32_t v4_to_uint(const std::string& ip_addr)
	{
		return asio::ip::make_address(ip_addr).to_v4().to_uint();
	}
}